namespace Shared.Cli;

public static class CliArguments
{
    public static bool HasCliArgs(this IReadOnlyDictionary<string, string?> args, params string[] names)
    {
        return names.Any(args.ContainsKey);
    }

    public static string? GetCliArgsValues(this IReadOnlyDictionary<string, string?> args, params string[] names)
    {
        foreach (var name in names)
        {
            if (!args.TryGetValue(name, out var value))
            {
                continue;
            }

            if (value is null)
            {
                throw new FormatException($"Option '{name}' requires a value");
            }

            return value;
        }

        return null;
    }
}
