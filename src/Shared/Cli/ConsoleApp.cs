namespace Shared.Cli;

public static class ConsoleApp
{
    public static async Task<int> RunAsync(string[] args,
        Action printHelp,
        Func<IReadOnlyDictionary<string, string?>, CancellationToken, Task> runAsync)
    {
        using var cts = new CancellationTokenSource();
        try
        {
            var launchOptions = Arguments.Parse(args);

            if (launchOptions.HasCliArgs("-h", "--help"))
            {
                printHelp();
                return 0;
            }

            Console.CancelKeyPress += (_, e) =>
            {
                e.Cancel = true;
                cts.Cancel();
            };

            await runAsync(launchOptions, cts.Token);
        }
        catch (Exception ex) when (ex is FormatException or OperationCanceledException)
        {
            Console.Error.WriteLine(
                $"""
                 Error: {ex.Message}.

                 Use -h or --help to list available options.
                 """);
            return 1;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex);
            return 1;
        }

        return 0;
    }
}
