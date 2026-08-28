using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace SerialWombatFirmwareUtility
{
    /// <summary>
    /// Converts Serial Wombat firmware .c files into the format used by the
    /// firmware download utility.
    /// </summary>
    public static class FirmwareFileFormatter
    {
        private sealed class FirmwareNaming
        {
            public FirmwareNaming(string outputBaseName, string macroBaseName)
            {
                OutputBaseName = outputBaseName;
                MacroBaseName = macroBaseName;
            }

            public string OutputBaseName { get; private set; }
            public string MacroBaseName { get; private set; }
        }

        // These entries reproduce the names in the supplied output ZIP.
        // Unknown firmware names are handled by the generic fallback below.
        private static readonly Dictionary<string, FirmwareNaming> NamingOverrides =
            new Dictionary<string, FirmwareNaming>(StringComparer.OrdinalIgnoreCase)
            {
                { "BrushedMotor",   new FirmwareNaming("brushedMotor",   "BRUSHED_MOTOR") },
                { "Communications", new FirmwareNaming("communications", "COMMUNICATIONS") },
                { "Default",        new FirmwareNaming("default",        "DEFAULT") },
                { "FrontPanel",     new FirmwareNaming("frontpanel",     "FRONT_PANEL") },
                { "IR",             new FirmwareNaming("IR",             "IR") },
                { "Keypad",         new FirmwareNaming("keypad",         "KEYPAD") },
                { "TM1637",         new FirmwareNaming("tm1637",         "TM1637") },
                { "UltraSonic",     new FirmwareNaming("ultrasonic",     "ULTRASONIC") }
            };

        // Expected example:
        // SerialWombat8B_224_BrushedMotor.c
        //                    ^^^ ^^^^^^^^^^^^
        //                    ver firmware name
        private static readonly Regex InputFileNameRegex = new Regex(
            @"^(?<product>.+?)_(?<version>\d{3,})_(?<firmware>.+)$",
            RegexOptions.Compiled);

        /// <summary>
        /// Processes all .c files in inputDirectory and writes the converted
        /// files to outputDirectory.
        /// </summary>
        /// <param name="inputDirectory">
        /// Directory containing source firmware .c files.
        /// </param>
        /// <param name="outputDirectory">
        /// Directory where converted firmware .c files will be written.
        /// The directory is created if it does not already exist.
        /// </param>
        /// <returns>The number of files processed.</returns>
        /// <exception cref="ArgumentException">
        /// Thrown if either directory argument is empty.
        /// </exception>
        /// <exception cref="DirectoryNotFoundException">
        /// Thrown if the input directory does not exist.
        /// </exception>
        /// <exception cref="InvalidDataException">
        /// Thrown if an input filename does not match the expected naming format.
        /// </exception>
        public static int ProcessDirectory(string inputDirectory, string outputDirectory)
        {
            if (string.IsNullOrWhiteSpace(inputDirectory))
                throw new ArgumentException(
                    "Input directory was not specified.",
                    nameof(inputDirectory));

            if (string.IsNullOrWhiteSpace(outputDirectory))
                throw new ArgumentException(
                    "Output directory was not specified.",
                    nameof(outputDirectory));

            if (!Directory.Exists(inputDirectory))
                throw new DirectoryNotFoundException(
                    "Input directory does not exist: " + inputDirectory);

            Directory.CreateDirectory(outputDirectory);

            string[] inputFiles =
                Directory.GetFiles(inputDirectory, "*.c", SearchOption.TopDirectoryOnly);

            Array.Sort(inputFiles, StringComparer.OrdinalIgnoreCase);

            foreach (string inputPath in inputFiles)
            {
                ProcessFile(inputPath, outputDirectory);
            }

            return inputFiles.Length;
        }

        /// <summary>
        /// Processes one firmware .c file.
        /// </summary>
        private static void ProcessFile(string inputPath, string outputDirectory)
        {
            string inputFileName = Path.GetFileName(inputPath);
            string inputStem = Path.GetFileNameWithoutExtension(inputPath);

            Match match = InputFileNameRegex.Match(inputStem);
            if (!match.Success)
            {
                throw new InvalidDataException(
                    "Input filename does not match the expected form " +
                    "Product_Version_Firmware.c: " + inputFileName);
            }

            string compactVersion = match.Groups["version"].Value;
            string firmwareName = match.Groups["firmware"].Value;
            string dottedVersion = ConvertVersion(compactVersion);

            FirmwareNaming naming;
            if (!NamingOverrides.TryGetValue(firmwareName, out naming))
            {
                naming = new FirmwareNaming(
                    LowerFirstCharacter(firmwareName),
                    ConvertToUpperSnakeCase(firmwareName));
            }

            string outputFileName = naming.OutputBaseName + "_fw.c";
            string outputPath = Path.Combine(outputDirectory, outputFileName);
            string firmwareMacro = naming.MacroBaseName + "_FIRMWARE";

            string inputText = File.ReadAllText(inputPath, Encoding.UTF8);
            string nl = Environment.NewLine;

            StringBuilder output = new StringBuilder(inputText.Length + 200);

            output.Append("#ifdef ").Append(firmwareMacro).Append(nl);
            output.Append("#define FIRMWARE_INCLUDED").Append(nl);
            output.Append("appImage[] =  //").Append(dottedVersion).Append(nl);
            output.Append("{").Append(nl);

            // Preserve all firmware data from the input file.
            output.Append(inputText);

            if (inputText.Length > 0 &&
                inputText[inputText.Length - 1] != '\r' &&
                inputText[inputText.Length - 1] != '\n')
            {
                output.Append(nl);
            }

            output.Append("};").Append(nl);
            output.Append("#endif").Append(nl);

            File.WriteAllText(
                outputPath,
                output.ToString(),
                new UTF8Encoding(false));
        }

        /// <summary>
        /// Converts a filename version such as 224 to 2.2.4,
        /// or 2210 to 2.2.10.
        /// </summary>
        private static string ConvertVersion(string compactVersion)
        {
            if (compactVersion.Length < 3)
            {
                throw new InvalidDataException(
                    "Version must contain at least three digits: " +
                    compactVersion);
            }

            return compactVersion.Substring(0, 1) + "." +
                   compactVersion.Substring(1, 1) + "." +
                   compactVersion.Substring(2);
        }

        private static string LowerFirstCharacter(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            if (text.Length == 1)
                return text.ToLowerInvariant();

            return char.ToLowerInvariant(text[0]) + text.Substring(1);
        }

        private static string ConvertToUpperSnakeCase(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            StringBuilder result = new StringBuilder(text.Length + 8);

            for (int i = 0; i < text.Length; ++i)
            {
                char current = text[i];

                if (i > 0 && char.IsUpper(current))
                {
                    char previous = text[i - 1];

                    bool previousIsLowerOrDigit =
                        char.IsLower(previous) || char.IsDigit(previous);

                    bool nextIsLower =
                        (i + 1 < text.Length) &&
                        char.IsLower(text[i + 1]);

                    if (previousIsLowerOrDigit || nextIsLower)
                        result.Append('_');
                }

                result.Append(char.ToUpperInvariant(current));
            }

            return result.ToString();
        }
    }
}
