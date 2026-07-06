namespace Shared.Cli;

public static class Arguments
{
    public static IReadOnlyDictionary<string, string?> Parse(string[] args)
    {
        var arguments = new Dictionary<string, string?>(
            StringComparer.OrdinalIgnoreCase);

        for (var index = 0; index < args.Length; index++)
        {
            var key = args[index];

            EnsureIsKey(key);

            if (NextTokenIsValue(args, index))
            {
                arguments[key] = args[++index];
            }
            else
            {
                arguments[key] = null;
            }
        }

        return arguments;
    }

    private static void EnsureIsKey(string token)
    {
        if (!token.StartsWith('-'))
        {
            throw new FormatException($"Unexpected argument '{token}'.");
        }
    }

    private static bool NextTokenIsValue(string[] args, int index)
    {
        return index + 1 < args.Length &&
               !args[index + 1].StartsWith('-');
    }
}
