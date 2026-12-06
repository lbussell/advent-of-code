#!/usr/bin/env dotnet
#:include Extensions.cs
#:include Input.cs
#:include Logging.cs

using AdventOfCode;
using static AdventOfCode.Logging;

const string Waypoints = "roygbv";

var runPart1 = args.Contains("--part1");
var program = Input.ReadAllText(2, args);

if (runPart1)
{
    bool[] part1TestResults =
    [
        Expect(RunDay1Program("obbvb"), 16),
        Expect(RunDay1Program("roygbv"), 11),
        Expect(RunDay1Program("vbgyor"), 30),
        Expect(RunDay1Program("vvvvvv"), 35),
    ];

    if (part1TestResults.All(pass => pass))
        Console.WriteLine($"Part 1 answer: {RunDay1Program(program)}");

    return;
}

int[][]? preferredWaypointsByStartingPosition = null;

bool[] part2TestResults =
[
    Expect(RunDay2Program("rybryb"), 32),
    Expect(RunDay2Program("vrvbvg"), 33),
    Expect(RunDay2Program("groovyyoyo"), 55),
    Expect(RunDay2Program("roygbvroygbvroygbv"), 103),
];

if (part2TestResults.All(pass => pass))
    Console.WriteLine($"Part 2 answer: {RunDay2Program(program)}");


int RunDay2Program(string program)
{
    // precompute available opcode counts
    Dictionary<int, int> opcodeCountsByPosition =
        program
        .CountBy(c => c)
        .ToDictionary(kvp => IndexOf(kvp.Key), kvp => kvp.Value)
        .OrderBy(kvp => kvp.Key)
        .ToDictionary();

    // precompute preferred waypoints (farthest first)
    preferredWaypointsByStartingPosition ??=
        Enumerable.Range(0, Waypoints.Length)
        .Select(from =>
            Enumerable.Range(0, Waypoints.Length)
            .OrderByDescending(to => Distance(from, to))
            .ToArray())
        .ToArray();

    var newProgram = new char[program.Length];
    var position = 0;

    for (int pc = 0; pc < program.Length; pc += 1)
    {
        var localPosition = position % Waypoints.Length;
        var currentChar = Waypoints[localPosition];
        var preferredWaypoints = preferredWaypointsByStartingPosition[localPosition];

        var candidatePreferredWaypointIndex = 0;
        var nextWaypointIndex = preferredWaypoints[candidatePreferredWaypointIndex];
        while (opcodeCountsByPosition.GetValueOrDefault(nextWaypointIndex) <= 0)
            nextWaypointIndex = preferredWaypoints[++candidatePreferredWaypointIndex];

        opcodeCountsByPosition[nextWaypointIndex] -= 1;

        if (nextWaypointIndex > localPosition)
        {
            position += nextWaypointIndex - localPosition;
        }
        else
        {
            position += nextWaypointIndex - localPosition + Waypoints.Length;
        }
    }

    return position;
}

static int RunDay1Program(string program)
{
    var position = 0;

    for (int pc = 0; pc < program.Length; pc += 1)
    {
        var nextWaypoint = program[pc];
        var nextWaypointIndex = IndexOf(nextWaypoint);

        var localPosition = position % Waypoints.Length;
        var currentChar = Waypoints[localPosition];

        // if we don't have to wrap around...
        if (nextWaypointIndex > localPosition)
        {
            // just move directly there
            position += nextWaypointIndex - localPosition;
        }
        else
        {
            // otherwise wrap around.
            position += nextWaypointIndex - localPosition + Waypoints.Length;
        }
    }

    return position;
}

static int Distance(int from, int to)
{
    var localPosition = from % Waypoints.Length;
    return to > localPosition
        ? to - localPosition
        : to - localPosition + Waypoints.Length;
}

static int IndexOf(char c) => c switch
{
    'r' => 0,
    'o' => 1,
    'y' => 2,
    'g' => 3,
    'b' => 4,
    _ => 5,
};
