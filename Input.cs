namespace AdventOfCode;

public static class Input
{
    public static string[] ReadAllLines(int day, string[] args) =>
        Read(day, args, File.ReadAllLines);

    public static string ReadAllText(int day, string[] args) =>
        Read(day, args, File.ReadAllText);

    public static byte[] ReadAllBytes(int day, string[] args) =>
        Read(day, args, File.ReadAllBytes);

    private static T Read<T>(int day, string[] args, Func<string, T> read)
    {
        if (args.Any(a => a is "--help" or "-h" or "-?" or "/?"))
            ShowHelpAndExitWithCode(0, day);

        var basePath = $"./input/day{day:00}";
        var fileExtension = ".txt";

        var testIndex = Array.IndexOf(args, "--test");
        var filePath = testIndex >= 0
            ? testIndex + 1 < args.Length && int.TryParse(args[testIndex + 1], out var testNumber)
                ? basePath + $"test{testNumber}" + fileExtension
                : basePath + "test" + fileExtension
            : basePath + fileExtension;

        try
        {
            return read(filePath);
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error: Failed to read input from {filePath}.");
            Console.WriteLine($"{e.Message}");
            Environment.Exit(1);
        }

        return default;
    }

    private static void ShowHelpAndExitWithCode(int exitCode, int day)
    {
        Console.WriteLine($"""
            Usage:
            `dotnet Day{day:00}.cs` - Run day with input ./input/day{day:00}.txt
            `dotnet Day{day:00}.cs --test` - Run day with input ./input/day{day:00}test.txt
            `dotnet Day{day:00}.cs --test 1` - Run day with input ./input/day{day:00}test1.txt
            """);

        Environment.Exit(exitCode);
    }
}
