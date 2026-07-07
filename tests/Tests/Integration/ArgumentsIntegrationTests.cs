using Shared.IO;

namespace Tests.Integration;

[Trait("Category", "Integration")]
public class ArgumentsIntegrationTests
{
    [Fact]
    public void EnsureOverwriteAllowed_ExistingNoForce_Throws()
    {
        var tempFile = Path.GetTempFileName();
        try
        {
            var ex = Assert.Throws<FormatException>(() => Files.EnsureOverwriteAllowed(tempFile, false));
            Assert.Contains("already exists", ex.Message);
        }
        finally
        {
            File.Delete(tempFile);
        }
    }

    [Fact]
    public void EnsureOverwriteAllowed_WithForce_DoesNotThrow()
    {
        var tempFile = Path.GetTempFileName();
        try
        {
            Files.EnsureOverwriteAllowed(tempFile, true);
        }
        finally
        {
            File.Delete(tempFile);
        }
    }
}
