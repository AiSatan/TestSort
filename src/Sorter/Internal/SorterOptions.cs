using Shared.Cli;

namespace Sorter.Internal;

internal record SorterOptions(string InputFile, string OutputFile, string TempDirectory, int RunSize)
{
    internal const int DefaultRunSize = 32 * 1024 * 1024;
    private const int MinRunSize = 1024 * 1024;

    internal static string HelpText =>
        $"""
         Sorter - Sorts '<Number>. <String>' lines by string part, then by number

         Usage:	Sorter --input <path> [options]

         Command options:
           -i, --input <path>         Set the input file path (required);
           -o, --output <path>        Set the output file path (default: <input>.sorted);
           -d, --dir <dir>            Set the directory for temporary sorted runs (default: system temp);
           -r, --run <bytes>          Set the in-memory sorted run size in bytes (default: {DefaultRunSize});
           -f, --force                Force override existing output file;
           -h, --help                 Show the help;
         """;

    internal static SorterOptions Parse(IReadOnlyDictionary<string, string?> launchOptions)
    {
        var input = ParseInput(launchOptions);
        var output = ParseOutput(launchOptions, input);
        var tempDirectory = ParseTempDirectory(launchOptions);
        var runSize = ParseRunSize(launchOptions);

        return new SorterOptions(input, output, tempDirectory, runSize);
    }

    private static string ParseInput(IReadOnlyDictionary<string, string?> options)
    {
        var input = options.GetCliArgsValues("-i", "--input");

        if (string.IsNullOrWhiteSpace(input))
        {
            throw new FormatException("Input file is required, use -i or --input");
        }

        input = Path.GetFullPath(input);

        if (!File.Exists(input))
        {
            throw new FormatException($"Input file '{input}' does not exist");
        }

        return input;
    }

    private static string ParseOutput(IReadOnlyDictionary<string, string?> options, string input)
    {
        var output = options.GetCliArgsValues("-o", "--output");

        output = string.IsNullOrWhiteSpace(output) ? $"{input}.sorted" : Path.GetFullPath(output);

        if (Path.EndsInDirectorySeparator(Path.GetFullPath(output)))
        {
            throw new FormatException("Output should be a file path, not a directory");
        }

        if (string.Equals(input, output, StringComparison.OrdinalIgnoreCase))
        {
            throw new FormatException("Output file must be different from the input file");
        }

        return output;
    }

    private static string ParseTempDirectory(IReadOnlyDictionary<string, string?> options)
    {
        var temp = options.GetCliArgsValues("-d", "--dir");

        if (temp is null)
        {
            return Path.GetTempPath();
        }

        temp = Path.GetFullPath(temp);

        if (!Directory.Exists(temp))
        {
            throw new FormatException($"Temp directory '{temp}' does not exist");
        }

        return temp;
    }

    private static int ParseRunSize(IReadOnlyDictionary<string, string?> options)
    {
        var run = options.GetCliArgsValues("-r", "--run");

        if (run is null)
        {
            return DefaultRunSize;
        }

        if (!int.TryParse(run, out var value) || value < MinRunSize)
        {
            throw new FormatException($"Invalid run size, must be at least {MinRunSize} bytes");
        }

        return value;
    }
}
