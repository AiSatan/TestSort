namespace Shared.IO;

public static class Files
{
    public static void EnsureOverwriteAllowed(string output, bool force)
    {
        if (File.Exists(output) && !force)
        {
            throw new FormatException("File already exists, use -f or --force to override");
        }
    }

    public static void TryDelete(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // ignored
        }
    }
}
