// https://adventofcode.com/2026/day/1
// var inputPath = "../sample.txt";
var inputPath = "../input.txt";

var input = await File.ReadAllTextAsync(inputPath);
var rankedNumbers = input.Trim().Split('\n')
        .Select(int.Parse)
        .CountBy(number => number)
        .OrderByDescending(entry => entry.Value)
        .Select(entry => entry.Key)
        .ToList();

var part1 = rankedNumbers
    .Take(3)
    .Aggregate(1, (product, number) => product * number);
var part2 = rankedNumbers
    .TakeLast(3)
    .Aggregate(1, (product, number) => product * number);

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");