#!/usr/bin/env dotnet
#:include Input.cs

using AdventOfCode;

// identify the three most common numbers in the list.
// return the product.
int answer = Input.ReadAllLines(1, args)
    .Select(int.Parse)
    .CountBy(n => n)
    //
    // Part 1
    // .OrderByDescending(kvp => kvp.Value)
    //
    // Part 2
    .OrderBy(kvp => kvp.Value)
    //
    .Select(kvp => kvp.Key)
    .Take(3)
    .Aggregate((product, n) => product * n);

Console.WriteLine(answer);
