namespace Sorter.Core.Format;

internal static class LineFormat
{
    private const string InvalidFormatMessage = "Line does not match the '<Number>. <String>' format";

    internal static ParsedLine Parse(ReadOnlySpan<byte> line)
    {
        var digitCount = CountDigits(line);

        if (digitCount == 0)
        {
            throw InvalidFormat();
        }

        var stringPartStart = SkipSeparator(line, digitCount);

        if (!long.TryParse(line[..digitCount], out var number))
        {
            throw InvalidFormat();
        }

        return new ParsedLine(number, stringPartStart);
    }

    internal static int Compare(ReadOnlySpan<byte> stringPartA, long numberA, ReadOnlySpan<byte> stringPartB,
        long numberB)
    {
        var result = stringPartA.SequenceCompareTo(stringPartB);

        if (result != 0)
        {
            return result;
        }

        return numberA.CompareTo(numberB);
    }

    private static int SkipSeparator(ReadOnlySpan<byte> line, int digitCount)
    {
        var textStart = digitCount + 1;

        if (textStart >= line.Length || line[digitCount] != (byte)'.')
        {
            throw InvalidFormat();
        }

        if (line[textStart] == (byte)' ')
        {
            textStart++;
        }

        if (textStart >= line.Length)
        {
            throw InvalidFormat();
        }

        return textStart;
    }

    private static int CountDigits(ReadOnlySpan<byte> line)
    {
        var count = 0;

        while (count < line.Length && IsDigit(line[count]))
        {
            count++;
        }

        return count;
    }

    private static bool IsDigit(byte value)
    {
        return value is >= (byte)'0' and <= (byte)'9';
    }

    private static FormatException InvalidFormat()
    {
        return new FormatException(InvalidFormatMessage);
    }
}
