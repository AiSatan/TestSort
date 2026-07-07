using Sorter.Internal;
using Tests.Helpers;

namespace Tests.Integration;

[Trait("Category", "Integration")]
public class SorterOptionsTests : IDisposable
{
    private readonly TempDirectory _tempDir = new();

    public void Dispose()
    {
        _tempDir.Dispose();
        GC.SuppressFinalize(this);
    }

    [Fact]
    public void Parse_WithAllValidArgs_ParsesCorrectly()
    {
        var input = _tempDir.NewFilePath();
        var output = _tempDir.NewFilePath();
        File.WriteAllText(input, "1.Apple\n");

        var args = new Dictionary<string, string?>
        {
            ["-i"] = input,
            ["-o"] = output,
            ["-d"] = _tempDir.FullPath,
            ["-r"] = "1048576"
        };

        var options = SorterOptions.Parse(args);

        Assert.Equal(input, options.InputFile);
        Assert.Equal(output, options.OutputFile);
        Assert.Equal(_tempDir.FullPath, options.TempDirectory);
        Assert.Equal(1048576, options.RunSize);
    }

    [Fact]
    public void Parse_WithDefaults_UsesDefaultValues()
    {
        var input = _tempDir.NewFilePath();
        File.WriteAllText(input, "1.Apple\n");

        var args = new Dictionary<string, string?>
        {
            ["-i"] = input
        };

        var options = SorterOptions.Parse(args);

        Assert.Equal($"{input}.sorted", options.OutputFile);
        Assert.Equal(Path.GetTempPath(), options.TempDirectory);
        Assert.Equal(SorterOptions.DefaultRunSize, options.RunSize);
    }

    [Fact]
    public void Parse_MissingInput_Throws()
    {
        var args = new Dictionary<string, string?>
        {
            ["-o"] = _tempDir.NewFilePath()
        };

        Assert.Throws<FormatException>(() => SorterOptions.Parse(args));
    }

    [Fact]
    public void Parse_OutputSameAsInput_Throws()
    {
        var input = _tempDir.NewFilePath();
        File.WriteAllText(input, "1.Apple\n");

        var args = new Dictionary<string, string?>
        {
            ["-i"] = input,
            ["-o"] = input
        };

        Assert.Throws<FormatException>(() => SorterOptions.Parse(args));
    }

    [Fact]
    public void Parse_InvalidRunSize_Throws()
    {
        var input = _tempDir.NewFilePath();
        File.WriteAllText(input, "1.Apple\n");

        var args = new Dictionary<string, string?>
        {
            ["-i"] = input,
            ["-r"] = "1024"
        };

        Assert.Throws<FormatException>(() => SorterOptions.Parse(args));
    }
}
