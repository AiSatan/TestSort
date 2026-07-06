namespace Generator.Core.Chunk;

internal readonly struct ChunkPlan
{
    internal long Count { get; }

    private readonly int _chunkSize;
    private readonly int _lastSize;

    private ChunkPlan(long count, int chunkSize, int lastSize)
    {
        Count = count;
        _chunkSize = chunkSize;
        _lastSize = lastSize;
    }

    internal static ChunkPlan Create(long totalSize, int chunkSize, int minLineSize)
    {
        if (totalSize < minLineSize)
        {
            throw new FormatException($"Total size must be at least {minLineSize} bytes");
        }

        if (chunkSize < minLineSize * 2)
        {
            throw new FormatException($"Chunk size must be at least {minLineSize * 2} bytes");
        }

        var fullChunks = totalSize / chunkSize;
        var lastChunkSize = (int)(totalSize % chunkSize);

        if (lastChunkSize == 0)
        {
            return new ChunkPlan(fullChunks, chunkSize, chunkSize);
        }

        if (lastChunkSize < minLineSize)
        {
            return new ChunkPlan(fullChunks, chunkSize, chunkSize + lastChunkSize);
        }

        return new ChunkPlan(fullChunks + 1, chunkSize, lastChunkSize);
    }

    internal int SizeOf(long index)
    {
        if (index == Count - 1)
        {
            return _lastSize;
        }

        return _chunkSize;
    }

    internal long OffsetOf(long index)
    {
        return index * _chunkSize;
    }
}
