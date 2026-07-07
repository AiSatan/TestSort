using System.Text;
using System.Text.RegularExpressions;

namespace Tests.Helpers;

internal static partial class GeneratedText
{
    [GeneratedRegex(@"^\d+\. .+$")] private static partial Regex LinePattern { get; }

    private static string[] Lines(byte[] content)
    {
        return Encoding.UTF8.GetString(content).Split('\n', StringSplitOptions.RemoveEmptyEntries);
    }

    private static string StringPart(string line)
    {
        return line[(line.IndexOf('.') + 2)..];
    }

    internal static void AssertValidLines(byte[] content)
    {
        var lines = Lines(content);
        Assert.NotEmpty(lines);
        Assert.All(lines, line => Assert.Matches(LinePattern, line));
    }

    internal static void AssertContainsDuplicateStringParts(byte[] content)
    {
        var stringParts = Lines(content).Select(StringPart);
        Assert.Contains(stringParts.GroupBy(part => part), group => group.Count() > 1);
    }
}
