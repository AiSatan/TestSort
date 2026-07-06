using Shared.Cli;

namespace Generator.Internal;

internal record GeneratorOptions(string OutputFile, long TargetFileSize, int ChunkSize, int? Seed)
{
    internal const long DefaultTargetFileSize = 1024;
    internal const int DefaultChunkSize = 4 * 1024 * 1024;

    internal static string HelpText =>
        $"""
         Generator - Generates a file containing lines formatted as '<Number>. <String>'

         Usage:	Generator --output <path> [options]

         Command options:
           -o, --output <path>        Set the output file path (required);
           -c, --chunk <bytes>        Set the size of independently generated chunks (default: {DefaultChunkSize});
           -t, --target <bytes>       Set the target size of the output file in bytes (default: {DefaultTargetFileSize});
           -s, --seed <value>         Set the random seed for reproducible output;
           -f, --force                Force override existing output file;
           -h, --help                 Show the help;
         """;

    internal static GeneratorOptions Parse(IReadOnlyDictionary<string, string?> launchOptions)
    {
        var output = ParseOutput(launchOptions);
        var targetFileSize = ParseTargetFileSize(launchOptions);
        var chunkSize = ParseChunkSize(launchOptions);
        var seed = ParseSeed(launchOptions);

        return new GeneratorOptions(output, targetFileSize, chunkSize, seed);
    }

    private static string ParseOutput(IReadOnlyDictionary<string, string?> options)
    {
        var output = options.GetCliArgsValues("-o", "--output");

        if (string.IsNullOrWhiteSpace(output))
        {
            throw new FormatException("Output file is required, use -o or --output");
        }

        output = Path.GetFullPath(output);

        if (Path.EndsInDirectorySeparator(output))
        {
            throw new FormatException("Output should be a file path, not a directory");
        }

        return output;
    }

    private static long ParseTargetFileSize(IReadOnlyDictionary<string, string?> options)
    {
        var size = options.GetCliArgsValues("-t", "--target");

        if (size is null)
        {
            return DefaultTargetFileSize;
        }

        if (!long.TryParse(size, out var value) || value < 1)
        {
            throw new FormatException("Invalid file size, must be a positive number");
        }

        return value;
    }

    private static int ParseChunkSize(IReadOnlyDictionary<string, string?> options)
    {
        var chunk = options.GetCliArgsValues("-c", "--chunk");

        if (chunk is null)
        {
            return DefaultChunkSize;
        }

        if (!int.TryParse(chunk, out var value) || value < 1)
        {
            throw new FormatException("Invalid chunk size, must be a positive number");
        }

        return value;
    }

    private static int? ParseSeed(IReadOnlyDictionary<string, string?> options)
    {
        var seed = options.GetCliArgsValues("-s", "--seed");

        if (seed is null)
        {
            return null;
        }

        if (!int.TryParse(seed, out var value))
        {
            throw new FormatException("Invalid seed value, must be an integer");
        }

        return value;
    }
}
