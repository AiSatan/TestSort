using Shared.Cli;

namespace Tests.Unit;

[Trait("Category", "Unit")]
public class ArgumentsTests
{
    [Fact]
    public void Parse_SimpleKeyValue_ReturnsCorrect()
    {
        var args = new[] { "-o", "out.txt", "--target", "1024" };

        var result = Arguments.Parse(args);

        Assert.Equal("out.txt", result["-o"]);
        Assert.Equal("1024", result["--target"]);
    }

    [Fact]
    public void Parse_FlagsWithoutValues_ReturnsNull()
    {
        var args = new[] { "-f", "--help" };

        var result = Arguments.Parse(args);

        Assert.Null(result["-f"]);
        Assert.Null(result["--help"]);
    }

    [Fact]
    public void HasCliArgs_FindsMatch()
    {
        var dict = new Dictionary<string, string?> { ["-f"] = null, ["-o"] = "out" };

        Assert.True(dict.HasCliArgs("-f"));
        Assert.True(dict.HasCliArgs("-o", "--output"));
        Assert.False(dict.HasCliArgs("--help"));
    }

    [Fact]
    public void GetCliArgsValues_ReturnsFirstMatch()
    {
        var dict = new Dictionary<string, string?> { ["-o"] = "out.txt" };

        Assert.Equal("out.txt", dict.GetCliArgsValues("-o", "--output"));
        Assert.Null(dict.GetCliArgsValues("--input"));
    }

    [Fact]
    public void Parse_EmptyArgs_ReturnsEmpty()
    {
        var result = Arguments.Parse([]);

        Assert.NotNull(result);
        Assert.Empty(result);
    }
}
