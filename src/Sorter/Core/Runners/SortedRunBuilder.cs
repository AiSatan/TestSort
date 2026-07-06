using System.Buffers;

namespace Sorter.Core.Runners;

internal sealed class SortedRunBuilder
{
    private static readonly int MaxParallelRunSorts = Math.Clamp(Environment.ProcessorCount / 2, 2, 4);

    private readonly string _inputFile;
    private readonly string _runDirectory;
    private readonly int _runSize;

    internal SortedRunBuilder(string inputFile, int runSize, string runDirectory)
    {
        _inputFile = inputFile;
        _runSize = runSize;
        _runDirectory = runDirectory;
    }

    internal async Task<List<string>> SplitIntoSortedRunsAsync(CancellationToken cancellationToken = default)
    {
        var runFiles = new List<string>();
        var pendingRuns = new List<Task>();
        using var sortSlots = new SemaphoreSlim(MaxParallelRunSorts);

        await using var input = new FileStream(
            _inputFile, FileMode.Open, FileAccess.Read, FileShare.Read, 1, FileOptions.SequentialScan);

        var buffer = new byte[_runSize];
        var carryLength = 0;

        try
        {
            while (input.Position < input.Length)
            {
                cancellationToken.ThrowIfCancellationRequested();
                EnsureCapacity(ref buffer, carryLength + _runSize);
                var read = await input.ReadAsync(buffer.AsMemory(carryLength, _runSize), cancellationToken);

                var available = carryLength + read;

                if (carryLength > 0)
                {
                    ThrowIfCarriedLineDoesNotFit(buffer, available);
                }

                var splitOffset = buffer.AsSpan(0, available).LastIndexOf((byte)'\n');

                if (splitOffset < 0)
                {
                    ThrowIfLineDoesNotFit(available, _runSize);
                    carryLength = available;
                    continue;
                }

                var runLength = splitOffset + 1;
                await QueueRunAsync(runFiles, pendingRuns, sortSlots, RentRunCopy(buffer, runLength), runLength,
                    cancellationToken);
                carryLength = available - runLength;
                Buffer.BlockCopy(buffer, runLength, buffer, 0, carryLength);
                ThrowIfLineDoesNotFit(carryLength, _runSize);
            }

            if (carryLength > 0)
            {
                ThrowIfLineDoesNotFit(carryLength, _runSize);
                await QueueRunAsync(runFiles, pendingRuns, sortSlots, RentRunCopy(buffer, carryLength), carryLength,
                    cancellationToken);
            }

            await Task.WhenAll(pendingRuns);

            return runFiles;
        }
        catch
        {
            await WaitForPendingRunsAsync(pendingRuns);
            throw;
        }
    }

    private async Task QueueRunAsync(List<string> runFiles, List<Task> pendingRuns, SemaphoreSlim sortSlots,
        byte[] runBuffer, int runLength, CancellationToken cancellationToken)
    {
        await sortSlots.WaitAsync(cancellationToken);

        var runFile = Path.Combine(_runDirectory, $"run{runFiles.Count}");
        runFiles.Add(runFile);
        pendingRuns.Add(SortAndWriteRunAsync(runBuffer, runLength, runFile, sortSlots));
    }

    private static async Task SortAndWriteRunAsync(byte[] data, int length, string file, SemaphoreSlim sortSlots)
    {
        try
        {
            await Task.Run(() => RunWriter.WriteSortedRun(file, data, length));
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(data);
            sortSlots.Release();
        }
    }

    private static async Task WaitForPendingRunsAsync(List<Task> pendingRuns)
    {
        try
        {
            await Task.WhenAll(pendingRuns);
        }
        catch
        {
            // ignored
        }
    }

    private static void EnsureCapacity(ref byte[] buffer, int requiredLength)
    {
        if (buffer.Length < requiredLength)
        {
            Array.Resize(ref buffer, requiredLength);
        }
    }

    private static byte[] RentRunCopy(byte[] buffer, int length)
    {
        var copy = ArrayPool<byte>.Shared.Rent(length);
        buffer.AsSpan(0, length).CopyTo(copy);
        return copy;
    }

    private void ThrowIfCarriedLineDoesNotFit(byte[] buffer, int available)
    {
        var firstNewline = buffer.AsSpan(0, available).IndexOf((byte)'\n');

        if (firstNewline >= 0)
        {
            ThrowIfLineDoesNotFit(firstNewline, _runSize);
        }
    }

    private static void ThrowIfLineDoesNotFit(int lineLength, int runSize)
    {
        if (lineLength >= runSize)
        {
            throw new FormatException($"A line does not fit within the configured run size of {runSize} bytes");
        }
    }
}
