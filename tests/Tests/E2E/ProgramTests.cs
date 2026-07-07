using Generator;

namespace Tests.E2E;

[Trait("Category", "E2E")]
public class ProgramTests
{
    [Theory]
    [InlineData("-h")]
    [InlineData("--help")]
    public async Task Main_HelpFlag_ReturnsSuccess(string flag)
    {
        Assert.Equal(0, await Program.Main([flag]));
    }

    [Fact]
    public async Task Main_ValidArguments_CreatesFileOfRequestedSize()
    {
        var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        try
        {
            Assert.Equal(0, await Program.Main(["-o", path, "-t", "256", "-f"]));
            Assert.Equal(256, new FileInfo(path).Length);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
