namespace Sorter.Core.Format;

internal sealed class LineEntryComparer : IComparer<LineEntry>
{
    private readonly byte[] _buffer;

    internal LineEntryComparer(byte[] buffer)
    {
        _buffer = buffer;
    }

    public int Compare(LineEntry x, LineEntry y)
    {
        return LineFormat.Compare(x.StringPart(_buffer), x.Number, y.StringPart(_buffer), y.Number);
    }
}
