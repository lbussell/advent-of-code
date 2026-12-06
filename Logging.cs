using System.Runtime.CompilerServices;

namespace AdventOfCode;

public static class Logging
{
    public static void Log<T>(T value, [CallerArgumentExpression(nameof(value))] string expression = "") =>
        Console.Write($"{expression}:{value}, ");

    public static void LogCollection<T>(IEnumerable<T> value) =>
        Console.WriteLine($"[{string.Join(", ", value)}]");

    public static void LogLine<T>(T value, [CallerArgumentExpression(nameof(value))] string expression = "") =>
        Console.WriteLine($"{expression}:{value}");

    public static bool Expect<T>(T value, T expected, [CallerArgumentExpression(nameof(value))] string expression = "")
    {
        var passed = EqualityComparer<T>.Default.Equals(value, expected);
        var previousColor = Console.ForegroundColor;

        Console.ForegroundColor = passed ? ConsoleColor.Green : ConsoleColor.Red;
        Console.Write(passed ? "[PASS]" : "[FAIL]");
        Console.ForegroundColor = previousColor;
        Console.WriteLine(passed
            ? $" {expression} => {value}"
            : $" {expression} => {value} (expected {expected})");

        return passed;
    }
}
