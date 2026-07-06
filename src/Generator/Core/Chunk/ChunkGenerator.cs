using System.Buffers.Text;
using System.Text;

namespace Generator.Core.Chunk;

internal sealed class ChunkGenerator : IChunkGenerator
{
    private const byte NewLine = (byte)'\n';
    private const int LineOverhead = 3;
    private const int ShortestNumberLength = 1;

    private readonly IVocabulary _vocabulary;

    internal ChunkGenerator(IVocabulary vocabulary)
    {
        _vocabulary = vocabulary;
        MinLineBytes = ShortestNumberLength + LineOverhead + vocabulary.ShortestWordLength;
    }

    public int MinLineBytes { get; }

    public void Fill(Span<byte> chunk, Random random)
    {
        if (chunk.Length < MinLineBytes)
        {
            throw new ArgumentException(
                $"A chunk of {chunk.Length} bytes cannot fit the shortest possible line of {MinLineBytes} bytes",
                nameof(chunk));
        }

        var position = 0;

        while (position < chunk.Length)
        {
            var destination = chunk[position..];

            if (TryWriteLine(destination, random, out var written) &&
                IsSpaceForNewLineAvailable(destination.Length - written))
            {
                position += written;
            }
            else
            {
                position += WriteFittingLine(destination, random);
            }
        }
    }

    private bool TryWriteLine(Span<byte> destination, Random random, out int written)
    {
        var text = _vocabulary.Pick(random);
        var textByteCount = Encoding.UTF8.GetByteCount(text);

        if (!TryWriteNumber(destination, random, LineOverhead + textByteCount, out var digitCount))
        {
            written = 0;
            return false;
        }

        written = CompleteLine(destination, digitCount, text);
        return true;
    }

    private int WriteFittingLine(Span<byte> destination, Random random)
    {
        if (!TryWriteNumber(destination, random, LineOverhead + _vocabulary.ShortestWordLength, out var digitCount))
        {
            throw new InvalidOperationException($"Failed to write a fitting line into {destination.Length} bytes");
        }

        var textLength = destination.Length - digitCount - LineOverhead;
        var text = _vocabulary.PickExact(random, textLength);

        return CompleteLine(destination, digitCount, text);
    }

    private static int CompleteLine(Span<byte> destination, int digitCount, string text)
    {
        destination[digitCount] = (byte)'.';
        destination[digitCount + 1] = (byte)' ';

        var contentStart = digitCount + 2;
        var textBytes = Encoding.UTF8.GetBytes(text, destination[contentStart..]);

        var lineEnd = contentStart + textBytes;
        destination[lineEnd] = NewLine;

        return lineEnd + 1;
    }

    private static bool TryWriteNumber(Span<byte> destination, Random random, int reservedBytesAfterNumber,
        out int digitCount)
    {
        var maxDigits = Math.Min(10, destination.Length - reservedBytesAfterNumber);

        if (maxDigits < 1)
        {
            digitCount = 0;
            return false;
        }

        var number = GetRandomNumberWithinMaxDigits(random, maxDigits);

        if (!Utf8Formatter.TryFormat(number, destination, out digitCount))
        {
            throw new InvalidOperationException($"Failed to format number {number}");
        }

        return true;
    }

    private static int GetRandomNumberWithinMaxDigits(Random random, int maxDigits)
    {
        return maxDigits < 10
            ? random.Next(1, (int)Math.Pow(10, maxDigits))
            : random.Next(1, int.MaxValue);
    }

    private bool IsSpaceForNewLineAvailable(int remaining)
    {
        return remaining <= 0 || remaining >= MinLineBytes;
    }
}
