using System.Diagnostics;
using System.Globalization;

namespace Shared.Reporting;

public static class Format
{
    private static readonly string[] Units = ["B", "KB", "MB", "GB", "TB"];

    public static string Size(long bytes)
    {
        if (bytes < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(bytes), bytes, "Byte count cannot be negative.");
        }

        if (bytes == 0)
        {
            return $"0 {Units[0]}";
        }

        var i = Math.Min((int)Math.Log(bytes, 1024), Units.Length - 1);
        var value = bytes / Math.Pow(1024, i);

        return $"{value.ToString("0.#", CultureInfo.InvariantCulture)} {Units[i]}";
    }

    public static string Elapsed(TimeSpan elapsed)
    {
        return $"{(long)elapsed.TotalMinutes}m {elapsed.Seconds}s {elapsed.Milliseconds}ms";
    }

    public static string Throughput(long bytes, TimeSpan elapsed)
    {
        if (elapsed.TotalSeconds == 0)
        {
            return "n/a";
        }

        var bytesPerSecond = (long)(bytes / elapsed.TotalSeconds);
        return $"{Size(bytesPerSecond)}/s";
    }

    public static string Result(long totalBytes, TimeSpan elapsed)
    {
        using var process = Process.GetCurrentProcess();

        return $"""
                Processed: {Size(totalBytes)}
                Peak memory: {Size(process.PeakWorkingSet64)}
                Elapsed: {Elapsed(elapsed)}
                Average throughput: {Throughput(totalBytes, elapsed)}
                """;
    }
}
