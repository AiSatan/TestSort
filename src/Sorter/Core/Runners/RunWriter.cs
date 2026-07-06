using Sorter.Core.Format;

namespace Sorter.Core.Runners;

internal static class RunWriter
{
    private const int RunWriteBufferSize = 1024 * 1024;

    internal static void WriteSortedRun(string path, byte[] buffer, int length)
    {
        var entries = ScanLines(buffer, length);
        entries.Sort(new LineEntryComparer(buffer));

        using var output = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None,
            RunWriteBufferSize);

        foreach (var entry in entries)
        {
            output.Write(buffer, entry.Start, entry.Length);
            output.WriteByte((byte)'\n');
        }
    }

    private static List<LineEntry> ScanLines(byte[] buffer, int length)
    {
        var entries = new List<LineEntry>();
        var position = 0;

        while (position < length)
        {
            var newlineOffset = buffer.AsSpan(position, length - position).IndexOf((byte)'\n');
            var lineEnd = newlineOffset < 0 ? length : position + newlineOffset;

            entries.Add(LineEntry.Parse(buffer, position, lineEnd));
            position = lineEnd + 1;
        }

        return entries;
    }
}
