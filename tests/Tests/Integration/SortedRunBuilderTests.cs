using Sorter.Core.Runners;
using Tests.Helpers;

namespace Tests.Integration;

[Trait("Category", "Integration")]
public class SortedRunBuilderTests : IDisposable
{
    private readonly TempDirectory _tempDir = new();

    public void Dispose()
    {
        _tempDir.Dispose();
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task SplitIntoSortedRuns_InputExceedsRunSize_ProducesMultipleSortedRuns()
    {
        string[] unsortedLines =
        [
            "8. Pear",
            "3. Pear",
            "5. Plum",
            "1. Plum",
            "9. Kiwi",
            "2. Kiwi",
        ];

        var runFiles = await SplitIntoRunsAsync(unsortedLines, runSize: 16);

        Assert.True(runFiles.Count > 1);

        foreach (var runFile in runFiles)
        {
            AssertSortedByStringThenNumber(await File.ReadAllLinesAsync(runFile));
        }

        Assert.Equal(Sorted(unsortedLines), Sorted(ReadAllLines(runFiles)));
    }

    [Fact]
    public async Task SplitIntoSortedRuns_LineSpansReadBuffer_KeepsLineIntact()
    {
        string[] lines =
        [
            "1. Fig",
            "2. Mango",
            "3. Lime",
        ];

        var runFiles = await SplitIntoRunsAsync(lines, runSize: 12);

        Assert.Equal(Sorted(lines), Sorted(ReadAllLines(runFiles)));
    }

    [Fact]
    public async Task SplitIntoSortedRuns_SingleLineExceedsRunSize_Throws()
    {
        var tooLongLine = "1. " + new string('A', 40);

        await Assert.ThrowsAsync<FormatException>(() => SplitIntoRunsAsync([tooLongLine], runSize: 16));
    }

    [Fact]
    public async Task SplitIntoSortedRuns_CarriedLineExceedsRunSize_Throws()
    {
        string[] lines =
        [
            "1. Fig",
            "2. " + new string('B', 40),
        ];

        await Assert.ThrowsAsync<FormatException>(() => SplitIntoRunsAsync(lines, runSize: 16));
    }

    [Fact]
    public async Task SplitIntoSortedRuns_NoTrailingNewline_KeepsLastLine()
    {
        var contentWithoutTrailingNewline = string.Join('\n', "2. Banana", "1. Apple");

        var runFiles = await SplitIntoRunsAsync(contentWithoutTrailingNewline, runSize: 1024);

        var runLines = ReadAllLines(runFiles);
        Assert.Equal(2, runLines.Count);
        Assert.Contains("1. Apple", runLines);
    }

    [Fact]
    public async Task SplitIntoSortedRuns_EmptyInput_ReturnsNoRuns()
    {
        var runFiles = await SplitIntoRunsAsync(string.Empty, runSize: 1024);

        Assert.Empty(runFiles);
    }

    [Fact]
    public async Task SplitIntoSortedRuns_CanceledToken_Throws()
    {
        var canceled = new CancellationTokenSource();
        await canceled.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => SplitIntoRunsAsync("1. Apple\n", runSize: 1024, canceled.Token));
    }

    private Task<List<string>> SplitIntoRunsAsync(string[] lines, int runSize) =>
        SplitIntoRunsAsync(string.Join('\n', lines) + '\n', runSize);

    private async Task<List<string>> SplitIntoRunsAsync(string content, int runSize, CancellationToken token = default)
    {
        var input = _tempDir.NewFilePath();
        await File.WriteAllTextAsync(input, content, token);

        var runDirectory = Path.Combine(_tempDir.FullPath, Path.GetRandomFileName());
        Directory.CreateDirectory(runDirectory);

        var builder = new SortedRunBuilder(input, runSize, runDirectory);
        return await builder.SplitIntoSortedRunsAsync(token);
    }

    private static List<string> ReadAllLines(IEnumerable<string> runFiles) =>
        runFiles.SelectMany(File.ReadAllLines).ToList();

    private static IEnumerable<string> Sorted(IEnumerable<string> lines) =>
        lines.OrderBy(line => line, StringComparer.Ordinal);

    private static void AssertSortedByStringThenNumber(IReadOnlyList<string> lines)
    {
        for (var i = 1; i < lines.Count; i++)
        {
            var previous = Parse(lines[i - 1]);
            var current = Parse(lines[i]);

            var byText = string.CompareOrdinal(previous.Text, current.Text);
            Assert.True(byText < 0 || (byText == 0 && previous.Number <= current.Number),
                $"'{lines[i - 1]}' must not come before '{lines[i]}'");
        }
    }

    private static (long Number, string Text) Parse(string line)
    {
        var parts = line.Split(". ", 2);
        return (long.Parse(parts[0]), parts[1]);
    }
}
