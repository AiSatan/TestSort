namespace Sorter.Core.Format;

internal readonly struct LineEntry
{
    internal int Start { get; }
    internal int Length { get; }
    internal long Number { get; }

    private readonly int _stringPartStart;

    private LineEntry(int start, int length, long number, int stringPartStart)
    {
        Start = start;
        Length = length;
        Number = number;
        _stringPartStart = stringPartStart;
    }

    internal static LineEntry Parse(byte[] buffer, int start, int end)
    {
        var length = end - start;

        if (EndsWithCarriageReturn(buffer, start, length))
        {
            length--;
        }

        var parsed = LineFormat.Parse(buffer.AsSpan(start, length));

        return new LineEntry(start, length, parsed.Number, start + parsed.StringPartStart);
    }

    private static bool EndsWithCarriageReturn(byte[] buffer, int start, int length)
    {
        return length > 0 && buffer[start + length - 1] == (byte)'\r';
    }

    internal ReadOnlySpan<byte> StringPart(byte[] buffer)
    {
        return buffer.AsSpan(_stringPartStart, Start + Length - _stringPartStart);
    }
}
