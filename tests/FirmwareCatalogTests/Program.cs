using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using WombatPanelWindowsForms;

static void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
}
static void Reject(Action action, string message)
{
    try { action(); } catch (InvalidDataException) { return; }
    throw new Exception(message);
}
static async Task RejectAsync<T>(Func<Task> action, string message) where T : Exception
{
    try { await action(); } catch (T) { return; }
    throw new Exception(message);
}

var bytes = Encoding.ASCII.GetBytes(":00000001FF\n");
var hash = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
var fixture = new
{
    schemaVersion = 1, chip = "SW8B", customBuildUrl = "https://youtu.be/cxfktizCmNE",
    pinModes = new[] { new { id = 0, name = "Digital I/O" }, new { id = 3, name = "Servo" },
        new { id = 11, name = "TM1637" }, new { id = 43, name = "Charlieplex" } },
    images = new[] {
        new { id = "Default", name = "Default", version = "2.2.6", file = "Default.hex", sha256 = hash, pinModes = new[] { 0, 3 } },
        new { id = "Display", name = "Display", version = "2.2.6", file = "Display.hex", sha256 = hash, pinModes = new[] { 0, 11 } },
        new { id = "Combo", name = "Combo", version = "2.2.6", file = "Combo.hex", sha256 = hash, pinModes = new[] { 0, 3, 11 } }
    }
};
var json = JsonSerializer.Serialize(fixture);
var catalog = FirmwareCatalog.Parse(json);
var state = new FirmwareSelection(catalog);
Check(state.HasMatches && state.SelectedImage == null, "Initial state");
state.SelectImage(catalog.Images[0]);
Check(state.CheckedModes.SetEquals(new[] { 0, 3 }), "Image selection must show all capabilities");
Check(catalog.Images.All(state.IsAvailable), "Viewing capabilities must allow switching images");
state.SelectImage(catalog.Images[1]);
Check(state.CheckedModes.SetEquals(new[] { 0, 11 }), "Switching images must remove the previous image's checks");
state.RequireModes(Array.Empty<int>());
Check(state.SelectedImage == null && catalog.Images.All(state.IsAvailable), "Clear all must reset selection and filters");
state.RequireModes(new[] { 3 });
Check(state.IsAvailable(catalog.Images[0]) && !state.IsAvailable(catalog.Images[1]) && state.IsAvailable(catalog.Images[2]), "Superset filtering");
state.RequireModes(new[] { 3, 11 });
Check(catalog.Images.Count(state.IsAvailable) == 1, "Multiple requirements must use AND");
state.SelectImage(catalog.Images[2]);
Check(state.CheckedModes.SetEquals(new[] { 0, 3, 11 }), "Selecting a match shows its full set");
state.RequireModes(new[] { 43 });
Check(!state.HasMatches && state.SelectedImage == null, "Custom-only mode must produce no matches");
state.RequireModes(Array.Empty<int>());
Check(state.HasMatches, "Removing requirements must restore matches");
Reject(() => FirmwareCatalog.Parse(json.Replace("\"schemaVersion\":1", "\"schemaVersion\":2")), "Reject unknown schema");
Reject(() => FirmwareCatalog.Parse(json.Replace("\"chip\":\"SW8B\"", "\"chip\":\"SW8C\"")), "Reject wrong chip");
Reject(() => FirmwareCatalog.Parse(json.Replace("Default.hex", "../Default.hex")), "Reject path traversal");
Reject(() => FirmwareCatalog.Parse(json.Replace(hash, "xyz")), "Reject malformed hashes");
Reject(() => FirmwareCatalog.Parse(json.Replace("\"id\":43", "\"id\":3")), "Reject duplicate modes");
Reject(() => FirmwareCatalog.Parse(json.Replace("\"pinModes\":[0,3]", "\"pinModes\":[0,99]")), "Reject unknown mode references");
Reject(() => FirmwareCatalog.Parse(json.Replace("https://youtu.be/", "http://youtu.be/")), "Reject insecure tutorial link");
Reject(() => FirmwareCatalog.Parse("null"), "Reject empty catalog");

using var handler = new FakeHandler(request => request.RequestUri!.AbsolutePath.EndsWith("firmware-catalog.json")
    ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json) }
    : new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(bytes) });
using var http = new HttpClient(handler);
var client = new FirmwareCatalogClient(http);
var loaded = await client.LoadAsync(CancellationToken.None);
Check(loaded.Images.Count == 3, "Load catalog over HTTP");
Check((await client.DownloadAsync(loaded.Images[0], CancellationToken.None)).SequenceEqual(bytes), "Verified download bytes");
handler.Respond = _ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("corrupt firmware") };
await RejectAsync<InvalidDataException>(() => client.DownloadAsync(loaded.Images[0], CancellationToken.None), "Corrupt downloads must be blocked");
handler.Respond = _ => new HttpResponseMessage(HttpStatusCode.NotFound);
await RejectAsync<HttpRequestException>(() => client.LoadAsync(CancellationToken.None), "404 catalog must fail");
await RejectAsync<HttpRequestException>(() => client.DownloadAsync(loaded.Images[0], CancellationToken.None), "404 download must fail");
handler.Respond = _ => throw new HttpRequestException("Offline");
await RejectAsync<HttpRequestException>(() => client.LoadAsync(CancellationToken.None), "Network failures must be surfaced");
using var cancellation = new CancellationTokenSource();
cancellation.Cancel();
await RejectAsync<OperationCanceledException>(() => client.LoadAsync(cancellation.Token), "Cancellation");

if (args.Length > 0)
{
    var path = Path.GetFullPath(args[0]);
    var published = FirmwareCatalog.Parse(File.ReadAllText(path));
    foreach (var image in published.Images)
    {
        var actual = SHA256.HashData(File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(path)!, image.File)));
        Check(Convert.ToHexString(actual).Equals(image.Sha256, StringComparison.OrdinalIgnoreCase), image.File + " hash");
    }
    var publishedState = new FirmwareSelection(published);
    publishedState.RequireModes(new[] { 3, 27 });
    Check(published.Images.Single(publishedState.IsAvailable).Id == "Ultrasonic", "Real servo + ultrasonic requirements");
    publishedState.RequireModes(new[] { 11, 37 });
    Check(!publishedState.HasMatches, "Real display + IR combination requires a custom build");
    publishedState.RequireModes(new[] { 43 });
    Check(!publishedState.HasMatches, "Real Charlieplex custom build");
    Console.WriteLine($"Validated published catalog and {published.Images.Count} firmware hashes.");
}
Console.WriteLine("Firmware catalog, selection, and HTTP tests passed.");

sealed class FakeHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
{
    public Func<HttpRequestMessage, HttpResponseMessage> Respond = respond;
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(Respond(request));
    }
}
