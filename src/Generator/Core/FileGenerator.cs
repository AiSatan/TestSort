using System.Buffers;
using Generator.Core.Chunk;
using Generator.Internal;
using Microsoft.Win32.SafeHandles;
using Shared.IO;

namespace Generator.Core;

internal sealed class FileGenerator
{
    private readonly IChunkGenerator _chunkGenerator;
    private readonly GeneratorOptions _options;

    internal FileGenerator(GeneratorOptions options, IChunkGenerator chunkGenerator)
    {
        _options = options;
        _chunkGenerator = chunkGenerator;
    }

    internal async Task GenerateAsync(CancellationToken cancellationToken = default)
    {
        var plan = ChunkPlan.Create(_options.TargetFileSize, _options.ChunkSize, _chunkGenerator.MinLineBytes);

        try
        {
            using var handle = File.OpenHandle(
                _options.OutputFile,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                FileOptions.Asynchronous,
                _options.TargetFileSize);

            RandomAccess.SetLength(handle, _options.TargetFileSize);

            var parallelism = new ParallelOptions { CancellationToken = cancellationToken };

            await Parallel.ForAsync(0L, plan.Count, parallelism, (index, token) =>
                WriteChunkAsync(handle, plan, index, token));
        }
        catch
        {
            Files.TryDelete(_options.OutputFile);
            throw;
        }
    }

    private async ValueTask WriteChunkAsync(SafeFileHandle handle, ChunkPlan plan, long index,
        CancellationToken cancellationToken)
    {
        var random = CreateChunkRandom(index);

        var size = plan.SizeOf(index);
        var buffer = ArrayPool<byte>.Shared.Rent(size);
        try
        {
            _chunkGenerator.Fill(buffer.AsSpan(0, size), random);
            await RandomAccess.WriteAsync(handle, buffer.AsMemory(0, size), plan.OffsetOf(index), cancellationToken);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }

    private Random CreateChunkRandom(long index)
    {
        return _options.Seed.HasValue
            ? new Random(unchecked(_options.Seed.Value * 397 + (int)index))
            : Random.Shared;
    }
}
