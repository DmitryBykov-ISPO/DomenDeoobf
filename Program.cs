namespace ConsoleApp;

using ProcessingLibrary.Services;

internal static class Program
{
    public static async Task<int> Main(string[] args)
    {
        // Если передан аргумент — считаем его путём к input.txt (допускаем префикс "--")
        // и пишем выходные рядом с input.txt. Иначе — работаем рядом с exe.
        string? arg = args.Length > 0 ? args[0] : null;
        if (!string.IsNullOrWhiteSpace(arg) && arg.StartsWith("--"))
            arg = arg[2..];

        var runner = new AppRunner();
        await runner.RunAsync(arg, baseDirForNoArg: null).ConfigureAwait(false);
        return 0;
    }
}
