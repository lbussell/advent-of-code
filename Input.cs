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
        var basePath = $"./input/day{day:00}";
        var fileExtension = ".txt";

        var filePath = args switch
        {
            [] => basePath + fileExtension,
            ["--test"] => basePath + "test" + fileExtension,
            ["--test", var s] => basePath + $"test{int.Parse(s)}" + fileExtension,
            ["--help"] or ["-h"] or ["-?"] or ["/?"] => ShowHelpAndExitWithCode(0, day),
            _ => ShowHelpAndExitWithCode(1, day),
        };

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

    private static string ShowHelpAndExitWithCode(int exitCode, int day)
    {
        Console.WriteLine($"""
            Usage:
            `dotnet Day{day:00}.cs` - Run day with input ./input/day{day:00}.txt
            `dotnet Day{day:00}.cs --test` - Run day with input ./input/day{day:00}test.txt
            `dotnet Day{day:00}.cs --test 1` - Run day with input ./input/day{day:00}test1.txt
            """);

        Environment.Exit(exitCode);
        return "";
    }
}
