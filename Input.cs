namespace AdventOfCode;

public static class Input
{
    public static string[] GetLines(int day, string[] args)
    {
        var filePath = GetInputFilePath(day, args);

        try
        {
            var lines = File.ReadAllLines(filePath);
            return lines;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error: Failed to read input from {filePath}.");
            Console.WriteLine($"{e.Message}");
            Environment.Exit(1);
        }

        return [];
    }

    private static string GetInputFilePath(int day, string[] args)
    {
        var basePath = $"./input/day{day:00}";
        var fileExtension = ".txt";

        return args switch
        {
            [] => basePath + fileExtension,
            ["--test"] => basePath + "test" + fileExtension,
            ["--test", var s] => basePath + $"test{int.Parse(s)}" + fileExtension,
            ["--help"] or ["-h"] or ["-?"] or ["/?"] => ShowHelpAndExitWithCode(0, day),
            _ => ShowHelpAndExitWithCode(1, day),
        };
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
