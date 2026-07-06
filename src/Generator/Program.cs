using System.Diagnostics;
using Generator.Core;
using Generator.Core.Chunk;
using Generator.Internal;
using Shared.Cli;
using Shared.IO;
using Shared.Reporting;

namespace Generator;

internal static class Program
{
    internal static Task<int> Main(string[] args)
    {
        return ConsoleApp.RunAsync(args, () => Console.WriteLine(GeneratorOptions.HelpText),
            async (launchOptions, cancellationToken) =>
            {
                var options = GeneratorOptions.Parse(launchOptions);

                Files.EnsureOverwriteAllowed(options.OutputFile, launchOptions.HasCliArgs("-f", "--force"));

                var vocabulary = new Vocabulary(options.Seed, options.TargetFileSize);
                var chunkGenerator = new ChunkGenerator(vocabulary);

                Console.WriteLine("Generating..");
                var stopwatch = Stopwatch.StartNew();
                {
                    var generator = new FileGenerator(options, chunkGenerator);
                    await generator.GenerateAsync(cancellationToken);
                }
                stopwatch.Stop();

                Console.WriteLine(Format.Result(options.TargetFileSize, stopwatch.Elapsed));
            });
    }
}
