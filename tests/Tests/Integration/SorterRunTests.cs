using System.Text;
using Sorter.Core.Runners;
using Tests.Helpers;

namespace Tests.Integration;

[Trait("Category", "Integration")]
public class SorterRunTests : IDisposable
{
    private readonly TempDirectory _tempDir = new();

    public void Dispose()
    {
        _tempDir.Dispose();
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task WriteSortedRun_SortsByStringThenNumber()
    {
        var sorted = await WriteSortedRunAsync(
            "415. Apple",
            "32. Cherry",
            "1. Apple",
            "2. Banana");

        Assert.Equal(
            [
                "1. Apple",
                "415. Apple",
                "2. Banana",
                "32. Cherry",
            ],
            sorted);
    }

    [Fact]
    public async Task WriteSortedRun_SameString_SortsByNumberNotLexicographically()
    {
        var sorted = await WriteSortedRunAsync("10. Apple", "9. Apple");

        Assert.Equal(["9. Apple", "10. Apple"], sorted);
    }

    [Fact]
    public async Task Merge_CombinesSortedRunsInOrder()
    {
        var merged = await MergeAsync(
            ["1. Apple", "9. Banana"],
            ["2. Apple", "3. Cherry"]);

        Assert.Equal(
            [
                "1. Apple",
                "2. Apple",
                "9. Banana",
                "3. Cherry",
            ],
            merged);
    }

    [Fact]
    public async Task Merge_DuplicateLinesAcrossRuns_KeepsAll()
    {
        var merged = await MergeAsync(
            ["1. Apple", "2. Banana"],
            ["1. Apple", "2. Banana"]);

        Assert.Equal(
            [
                "1. Apple",
                "1. Apple",
                "2. Banana",
                "2. Banana",
            ],
            merged);
    }

    [Fact]
    public async Task Merge_SingleRun_MovesItToOutput()
    {
        var run = _tempDir.NewFilePath();
        await File.WriteAllLinesAsync(run, ["1. Apple", "2. Banana"]);
        var output = _tempDir.NewFilePath();

        new RunMerger(output, _tempDir.FullPath).Merge([run]);

        Assert.False(File.Exists(run));
        Assert.Equal(["1. Apple", "2. Banana"], await File.ReadAllLinesAsync(output));
    }

    [Fact]
    public async Task Merge_MoreRunsThanFitInOnePass_SortsAllAndDeletesRuns()
    {
        var runDirectory = Path.Combine(_tempDir.FullPath, "runs");
        Directory.CreateDirectory(runDirectory);

        const int runCount = 130;
        var expected = Enumerable.Range(1, runCount).Select(number => $"{number}. Fruit").ToArray();

        var runFiles = new List<string>();
        foreach (var line in expected.Reverse())
        {
            var run = Path.Combine(runDirectory, $"run{runFiles.Count}");
            await File.WriteAllLinesAsync(run, [line]);
            runFiles.Add(run);
        }

        var output = _tempDir.NewFilePath();
        new RunMerger(output, runDirectory).Merge(runFiles);

        Assert.Equal(expected, await File.ReadAllLinesAsync(output));
        Assert.Empty(Directory.GetFiles(runDirectory));
    }

    private async Task<string[]> WriteSortedRunAsync(params string[] lines)
    {
        var buffer = Encoding.UTF8.GetBytes(string.Join('\n', lines) + '\n');
        var run = _tempDir.NewFilePath();

        RunWriter.WriteSortedRun(run, buffer, buffer.Length);

        return await File.ReadAllLinesAsync(run);
    }

    private async Task<string[]> MergeAsync(params string[][] runs)
    {
        var runFiles = new List<string>();
        foreach (var run in runs)
        {
            var path = _tempDir.NewFilePath();
            await File.WriteAllLinesAsync(path, run);
            runFiles.Add(path);
        }

        var output = _tempDir.NewFilePath();
        new RunMerger(output, _tempDir.FullPath).Merge(runFiles);

        return await File.ReadAllLinesAsync(output);
    }
}
