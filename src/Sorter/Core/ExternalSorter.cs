using Shared.IO;
using Sorter.Core.Runners;
using Sorter.Internal;

namespace Sorter.Core;

internal sealed class ExternalSorter
{
    private readonly SorterOptions _options;

    internal ExternalSorter(SorterOptions options)
    {
        _options = options;
    }

    internal async Task SortAsync(CancellationToken cancellationToken = default)
    {
        var runDirectory = CreateRunDirectory();

        try
        {
            var builder = new SortedRunBuilder(_options.InputFile, _options.RunSize, runDirectory);
            var runFiles = await builder.SplitIntoSortedRunsAsync(cancellationToken);

            if (runFiles.Count == 0)
            {
                throw new FormatException("Input file is empty");
            }

            var merger = new RunMerger(_options.OutputFile, runDirectory);
            merger.Merge(runFiles, cancellationToken);
        }
        catch
        {
            Files.TryDelete(_options.OutputFile);
            throw;
        }
        finally
        {
            DeleteRunDirectory(runDirectory);
        }
    }

    private string CreateRunDirectory()
    {
        var runDirectory = Path.Combine(_options.TempDirectory, $"TestFileSort-{Path.GetRandomFileName()}");
        Directory.CreateDirectory(runDirectory);
        return runDirectory;
    }

    private static void DeleteRunDirectory(string runDirectory)
    {
        if (Directory.Exists(runDirectory))
        {
            Directory.Delete(runDirectory, true);
        }
    }
}
