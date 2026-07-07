using Generator.Internal;

namespace Tests.Unit;

[Trait("Category", "Unit")]
public class GeneratorOptionsTests
{
    [Fact]
    public void Parse_WithAllValidArgs_ParsesCorrectly()
    {
        var args = new Dictionary<string, string?>
        {
            ["-o"] = "/tmp/out.txt",
            ["-t"] = "2048",
            ["-c"] = "512",
            ["--seed"] = "42"
        };

        var options = GeneratorOptions.Parse(args);

        Assert.Equal("out.txt", Path.GetFileName(options.OutputFile));
        Assert.Equal(2048, options.TargetFileSize);
        Assert.Equal(512, options.ChunkSize);
        Assert.Equal(42, options.Seed);
    }

    [Fact]
    public void Parse_MissingOutput_Throws()
    {
        var args = new Dictionary<string, string?>
        {
            ["-t"] = "1024"
        };

        Assert.Throws<FormatException>(() => GeneratorOptions.Parse(args));
    }

    [Fact]
    public void Parse_OutputIsDirectory_Throws()
    {
        var args = new Dictionary<string, string?>
        {
            ["-o"] = "/tmp/"
        };

        Assert.Throws<FormatException>(() => GeneratorOptions.Parse(args));
    }

    [Fact]
    public void Parse_InvalidTargetSize_Throws()
    {
        var args = new Dictionary<string, string?>
        {
            ["-o"] = "/tmp/out.txt",
            ["-t"] = "not-a-number"
        };

        Assert.Throws<FormatException>(() => GeneratorOptions.Parse(args));
    }

    [Fact]
    public void Parse_ZeroTargetSize_Throws()
    {
        var args = new Dictionary<string, string?>
        {
            ["-o"] = "/tmp/out.txt",
            ["-t"] = "0"
        };

        Assert.Throws<FormatException>(() => GeneratorOptions.Parse(args));
    }

    [Fact]
    public void Parse_InvalidChunkSize_Throws()
    {
        var args = new Dictionary<string, string?>
        {
            ["-o"] = "/tmp/out.txt",
            ["-c"] = "-5"
        };

        Assert.Throws<FormatException>(() => GeneratorOptions.Parse(args));
    }

    [Fact]
    public void Parse_InvalidSeed_Throws()
    {
        var args = new Dictionary<string, string?>
        {
            ["-o"] = "/tmp/out.txt",
            ["--seed"] = "not-an-int"
        };

        Assert.Throws<FormatException>(() => GeneratorOptions.Parse(args));
    }

    [Fact]
    public void Parse_WithDefaults_UsesDefaultValues()
    {
        var args = new Dictionary<string, string?>
        {
            ["-o"] = "/tmp/out.txt"
        };

        var options = GeneratorOptions.Parse(args);

        Assert.Equal(GeneratorOptions.DefaultTargetFileSize, options.TargetFileSize);
        Assert.Equal(GeneratorOptions.DefaultChunkSize, options.ChunkSize);
        Assert.Null(options.Seed);
    }

    [Fact]
    public void Parse_OptionWithoutValue_Throws()
    {
        var args = new Dictionary<string, string?>
        {
            ["-o"] = "/tmp/out.txt",
            ["-t"] = null
        };

        Assert.Throws<FormatException>(() => GeneratorOptions.Parse(args));
    }

    [Fact]
    public void Parse_SeedZero_IsValid()
    {
        var args = new Dictionary<string, string?>
        {
            ["-o"] = "/tmp/out.txt",
            ["--seed"] = "0"
        };

        var options = GeneratorOptions.Parse(args);

        Assert.Equal(0, options.Seed);
    }
}
