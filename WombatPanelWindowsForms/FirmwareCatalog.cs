using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace WombatPanelWindowsForms
{
    public sealed class FirmwareTarget
    {
        public static readonly FirmwareTarget SW8B = new FirmwareTarget("SW8B", "8B", "SerialWombat8B");
        public static readonly FirmwareTarget SW8C = new FirmwareTarget("SW8C", "8C", "SerialWombat8C");
        public static readonly FirmwareTarget SW18AB = new FirmwareTarget("SW18AB", "18AB", "SerialWombat18A_18B");
        public string Chip { get; }
        public string DisplayName { get; }
        public string ReleasePath { get; }

        private FirmwareTarget(string chip, string name, string directory)
        {
            Chip = chip;
            DisplayName = "Serial Wombat " + name;
            ReleasePath = directory + "/releases/latest/";
        }

        public static FirmwareTarget ForChip(string chip) => chip switch
        {
            "SW8B" => SW8B,
            "SW8C" => SW8C,
            "SW18AB" => SW18AB,
            _ => throw new ArgumentException("Unsupported firmware target.", nameof(chip))
        };
    }

    // Shared by the three chip-specific releases/latest/firmware-catalog.json files.
    public sealed class FirmwareCatalog
    {
        public int SchemaVersion { get; set; }
        public string Chip { get; set; }
        public string CustomBuildUrl { get; set; }
        public List<FirmwarePinMode> PinModes { get; set; }
        public List<FirmwareImage> Images { get; set; }

        public static FirmwareCatalog Parse(string json, string expectedChip = "SW8B")
        {
            var target = FirmwareTarget.ForChip(expectedChip);
            var catalog = JsonSerializer.Deserialize<FirmwareCatalog>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (catalog == null || catalog.SchemaVersion != 1 || catalog.Chip != target.Chip ||
                catalog.PinModes == null || catalog.PinModes.Count == 0 ||
                catalog.Images == null)
                throw new InvalidDataException($"The {target.Chip} firmware catalog is missing, unsupported, or for a different chip.");

            if (catalog.PinModes.Any(p => p == null || p.Id < 0 || p.Id > 255 || string.IsNullOrWhiteSpace(p.Name)) ||
                catalog.PinModes.Select(p => p.Id).Distinct().Count() != catalog.PinModes.Count)
                throw new InvalidDataException("The firmware catalog contains invalid pin modes.");

            var modeIds = catalog.PinModes.Select(p => p.Id).ToHashSet();
            if (catalog.Images.Any(i => i == null || string.IsNullOrWhiteSpace(i.Id) ||
                    string.IsNullOrWhiteSpace(i.Name) || string.IsNullOrWhiteSpace(i.Version) ||
                    !IsHexFilename(i.File) || i.Sha256 == null || i.Sha256.Length != 64 ||
                    i.Sha256.Any(c => !Uri.IsHexDigit(c)) || i.PinModes == null || i.PinModes.Count == 0 ||
                    i.PinModes.Any(id => !modeIds.Contains(id)) || i.PinModes.Distinct().Count() != i.PinModes.Count) ||
                catalog.Images.Select(i => i.Id).Distinct().Count() != catalog.Images.Count ||
                catalog.Images.Select(i => i.File).Distinct(StringComparer.OrdinalIgnoreCase).Count() != catalog.Images.Count)
                throw new InvalidDataException("The firmware catalog contains invalid images.");

            if (!Uri.TryCreate(catalog.CustomBuildUrl, UriKind.Absolute, out var video) ||
                video.Scheme != Uri.UriSchemeHttps ||
                (video.Host != "youtu.be" && video.Host != "www.youtube.com" && video.Host != "youtube.com"))
                throw new InvalidDataException("The custom firmware tutorial link is invalid.");
            return catalog;
        }

        private static bool IsHexFilename(string name) => !string.IsNullOrWhiteSpace(name) &&
            name.EndsWith(".hex", StringComparison.OrdinalIgnoreCase) &&
            name.All(c => char.IsAsciiLetterOrDigit(c) || c == '_' || c == '-' || c == '.');
    }

    public sealed class FirmwarePinMode
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public sealed class FirmwareImage
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Version { get; set; }
        public string File { get; set; }
        public string Sha256 { get; set; }
        public List<int> PinModes { get; set; }
    }

    // Selecting an image displays capabilities; editing checkboxes starts a requirements search.
    public sealed class FirmwareSelection
    {
        public FirmwareCatalog Catalog { get; }
        public FirmwareImage SelectedImage { get; private set; }
        public HashSet<int> CheckedModes { get; private set; } = new HashSet<int>();
        public bool Filtering { get; private set; }

        public FirmwareSelection(FirmwareCatalog catalog) { Catalog = catalog; }

        public bool IsAvailable(FirmwareImage image) => !Filtering || CheckedModes.IsSubsetOf(image.PinModes);
        public bool HasMatches => Catalog.Images.Any(IsAvailable);

        public void SelectImage(FirmwareImage image)
        {
            if (!Catalog.Images.Contains(image) || !IsAvailable(image))
                throw new InvalidOperationException("This image does not support the requested pin modes.");
            SelectedImage = image;
            CheckedModes = image.PinModes.ToHashSet();
            Filtering = false;
        }

        public void RequireModes(IEnumerable<int> modes)
        {
            var required = modes.ToHashSet();
            if (!required.IsSubsetOf(Catalog.PinModes.Select(p => p.Id)))
                throw new ArgumentException("Unknown pin mode.", nameof(modes));
            CheckedModes = required;
            SelectedImage = null;
            Filtering = true;
        }
    }

    public sealed class FirmwareCatalogClient
    {
        private static readonly Uri RepositoryRoot = new Uri(
            "https://raw.githubusercontent.com/BroadwellConsultingInc/SerialWombat/main/");
        private readonly HttpClient http;
        private readonly FirmwareTarget target;
        public Uri LatestUri { get; }

        public FirmwareCatalogClient(HttpClient httpClient, FirmwareTarget firmwareTarget = null)
        {
            http = httpClient;
            target = firmwareTarget ?? FirmwareTarget.SW8B;
            LatestUri = new Uri(RepositoryRoot, target.ReleasePath);
        }

        public async Task<FirmwareCatalog> LoadAsync(CancellationToken cancellationToken)
        {
            using var response = await http.GetAsync(new Uri(LatestUri, "firmware-catalog.json"), cancellationToken);
            response.EnsureSuccessStatusCode();
            return FirmwareCatalog.Parse(await response.Content.ReadAsStringAsync(cancellationToken), target.Chip);
        }

        public async Task<byte[]> DownloadAsync(FirmwareImage image, CancellationToken cancellationToken)
        {
            using var response = await http.GetAsync(new Uri(LatestUri, image.File), cancellationToken);
            response.EnsureSuccessStatusCode();
            var bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
            if (!Convert.ToHexString(SHA256.HashData(bytes)).Equals(image.Sha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("The downloaded firmware does not match the catalog. Reload the catalog and try again.");
            return bytes;
        }
    }
}
