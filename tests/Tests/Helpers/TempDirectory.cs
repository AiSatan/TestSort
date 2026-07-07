namespace Tests.Helpers;

internal sealed class TempDirectory : IDisposable
{
    internal string FullPath { get; } = Directory.CreateTempSubdirectory("gen-test").FullName;

    public void Dispose()
    {
        Directory.Delete(FullPath, true);
    }

    internal string NewFilePath()
    {
        return Path.Combine(FullPath, Path.GetRandomFileName());
    }
}
