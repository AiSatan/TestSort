namespace Generator.Core.Chunk;

internal interface IChunkGenerator
{
    int MinLineBytes { get; }

    void Fill(Span<byte> chunk, Random random);
}
