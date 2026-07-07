using Sorter;
using Tests.Helpers;

namespace Tests.E2E;

[Trait("Category", "E2E")]
public class GeneratorAndSortE2ETests : IDisposable
{
    private readonly TempDirectory _tempDir = new();

    public void Dispose()
    {
        _tempDir.Dispose();
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task ForceFlag_OverwritesExistingOutput()
    {
        var unsorted = _tempDir.NewFilePath();
        var sorted = _tempDir.NewFilePath();

        await File.WriteAllTextAsync(unsorted, "2.Banana\n1.Apple\n");

        Assert.Equal(0, await Program.Main(["-i", unsorted, "-o", sorted, "-d", _tempDir.FullPath]));
        Assert.Equal(0, await Program.Main(["-i", unsorted, "-o", sorted, "-d", _tempDir.FullPath, "-f"]));

        Assert.Equal(["1.Apple", "2.Banana"], await File.ReadAllLinesAsync(sorted));
    }

    [Fact]
    public async Task SortWithoutForce_OnExistingOutput_Throws()
    {
        var unsorted = _tempDir.NewFilePath();
        var sorted = _tempDir.NewFilePath();

        await File.WriteAllTextAsync(unsorted, "2.Banana\n1.Apple\n");
        Assert.Equal(0, await Program.Main(["-i", unsorted, "-o", sorted, "-d", _tempDir.FullPath]));

        var exitCode = await Program.Main(["-i", unsorted, "-o", sorted, "-d", _tempDir.FullPath]);
        Assert.Equal(1, exitCode);
        Assert.Equal(["1.Apple", "2.Banana"], await File.ReadAllLinesAsync(sorted));
    }

    [Fact]
    public async Task SortEmptyInput_ReturnsError()
    {
        var unsorted = _tempDir.NewFilePath();
        var sorted = _tempDir.NewFilePath();

        await File.WriteAllTextAsync(unsorted, string.Empty);

        var exitCode = await Program.Main(["-i", unsorted, "-o", sorted, "-d", _tempDir.FullPath]);

        Assert.Equal(1, exitCode);
        Assert.False(File.Exists(sorted));
    }

    [Fact]
    public async Task GenerateAndSort_CorrectOrder()
    {
        var unsorted = _tempDir.NewFilePath();
        var sorted = _tempDir.NewFilePath();

        Assert.Equal(0, await Generator.Program.Main(["-o", unsorted, "-t", "50000", "-s", "42"]));
        Assert.Equal(0, await Program.Main(["-i", unsorted, "-o", sorted, "-d", _tempDir.FullPath]));

        var inputLines = await File.ReadAllLinesAsync(unsorted);
        var sortedLines = await File.ReadAllLinesAsync(sorted);

        Assert.Equal(inputLines.Length, sortedLines.Length);
        Assert.Equal(
            inputLines.OrderBy(line => line, StringComparer.Ordinal),
            sortedLines.OrderBy(line => line, StringComparer.Ordinal));

        var parsed = sortedLines.Select(ParseLine).ToList();

        for (var i = 1; i < parsed.Count; i++)
        {
            var prev = parsed[i - 1];
            var curr = parsed[i];

            var textCompare = string.CompareOrdinal(prev.Text, curr.Text);
            Assert.True(textCompare <= 0,
                $"Line {i - 1} ('{prev.Text}') should be <= line {i} ('{curr.Text}')");

            if (textCompare == 0)
            {
                Assert.True(prev.Number <= curr.Number,
                    $"Same text '{prev.Text}': number {prev.Number} should be <= {curr.Number}");
            }
        }
    }

    [Fact]
    public async Task AssignmentExample_SortsAsExpected()
    {
        var unsorted = _tempDir.NewFilePath();
        var sorted = _tempDir.NewFilePath();

        await File.WriteAllLinesAsync(unsorted,
        [
            "415. Apple",
            "30432. Something something something",
            "1. Apple",
            "32. Cherry is the best",
            "2. Banana is yellow"
        ]);

        Assert.Equal(0, await Program.Main(["-i", unsorted, "-o", sorted, "-d", _tempDir.FullPath]));

        Assert.Equal(
        [
            "1. Apple",
            "415. Apple",
            "2. Banana is yellow",
            "32. Cherry is the best",
            "30432. Something something something"
        ], await File.ReadAllLinesAsync(sorted));
    }

    private static Line ParseLine(string line)
    {
        var dotIndex = line.IndexOf('.', StringComparison.Ordinal);
        Assert.True(dotIndex > 0, $"Line '{line}' does not start with a number part");
        Assert.True(long.TryParse(line.AsSpan(0, dotIndex), out var number),
            $"Line '{line}' has an invalid number part");

        var text = line[(dotIndex + 1)..];

        if (text.StartsWith(' '))
        {
            text = text[1..];
        }

        Assert.True(text.Length > 0, $"Line '{line}' has an empty string part");

        return new Line(number, text);
    }

    private sealed record Line(long Number, string Text);
}
