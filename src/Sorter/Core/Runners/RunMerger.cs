namespace Sorter.Core.Runners;

internal sealed class RunMerger
{
    private const int MaxOpenRunsPerMerge = 128;
    private const int RunReadBufferSize = 256 * 1024;
    private const int OutputWriteBufferSize = 1024 * 1024;

    private static readonly int MaxParallelMerges = Math.Min(Environment.ProcessorCount, 4);

    private readonly string _outputFile;
    private readonly string _runDirectory;

    internal RunMerger(string outputFile, string runDirectory)
    {
        _outputFile = outputFile;
        _runDirectory = runDirectory;
    }

    internal void Merge(List<string> runFiles, CancellationToken cancellationToken = default)
    {
        var remaining = runFiles;
        var pass = 0;

        while (remaining.Count > MaxOpenRunsPerMerge)
        {
            pass++;
            remaining = MergePass(remaining, pass, cancellationToken);
        }

        if (remaining.Count == 1)
        {
            MoveSingleRunToOutput(remaining[0]);
            return;
        }

        MergeInto(_outputFile, remaining, cancellationToken);

        foreach (var runFile in remaining)
        {
            File.Delete(runFile);
        }
    }

    private List<string> MergePass(List<string> runFiles, int pass, CancellationToken cancellationToken)
    {
        var groups = runFiles.Chunk(MaxOpenRunsPerMerge).ToList();
        var merged = new string[groups.Count];

        var parallelism = new ParallelOptions
        {
            MaxDegreeOfParallelism = MaxParallelMerges,
            CancellationToken = cancellationToken
        };

        Parallel.For(0, groups.Count, parallelism, groupIndex =>
        {
            var target = Path.Combine(_runDirectory, $"merge{pass}-{groupIndex}");
            MergeInto(target, groups[groupIndex], cancellationToken);
            merged[groupIndex] = target;

            foreach (var runFile in groups[groupIndex])
            {
                File.Delete(runFile);
            }
        });

        return merged.ToList();
    }

    private void MoveSingleRunToOutput(string runFile)
    {
        File.Move(runFile, _outputFile, true);
    }

    private static void MergeInto(string targetFile, IReadOnlyList<string> runFiles,
        CancellationToken cancellationToken)
    {
        var readers = new List<RunReader>();

        try
        {
            var nextLines = new PriorityQueue<RunReader, RunReader>();

            foreach (var runFile in runFiles)
            {
                var reader = new RunReader(runFile, RunReadBufferSize);
                readers.Add(reader);

                if (reader.ReadLine())
                {
                    nextLines.Enqueue(reader, reader);
                }
            }

            using var output = new FileStream(
                targetFile, FileMode.Create, FileAccess.Write, FileShare.None, OutputWriteBufferSize);

            while (nextLines.TryDequeue(out var reader, out _))
            {
                cancellationToken.ThrowIfCancellationRequested();
                reader.WriteCurrentTo(output);

                if (reader.ReadLine())
                {
                    nextLines.Enqueue(reader, reader);
                }
            }
        }
        finally
        {
            foreach (var reader in readers)
            {
                reader.Dispose();
            }
        }
    }
}
