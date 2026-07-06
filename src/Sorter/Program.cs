using System.Diagnostics;
using Shared.Cli;
using Shared.IO;
using Shared.Reporting;
using Sorter.Core;
using Sorter.Internal;

namespace Sorter;

internal static class Program
{
    internal static Task<int> Main(string[] args)
    {
        return ConsoleApp.RunAsync(args, () => Console.WriteLine(SorterOptions.HelpText),
            async (launchOptions, cancellationToken) =>
            {
                var options = SorterOptions.Parse(launchOptions);

                Files.EnsureOverwriteAllowed(options.OutputFile, launchOptions.HasCliArgs("-f", "--force"));

                Console.WriteLine("Sorting..");
                var stopwatch = Stopwatch.StartNew();
                {
                    var sorter = new ExternalSorter(options);
                    await sorter.SortAsync(cancellationToken);
                }
                stopwatch.Stop();

                var inputBytes = new FileInfo(options.InputFile).Length;
                Console.WriteLine(Format.Result(inputBytes, stopwatch.Elapsed));
            });
    }
}
