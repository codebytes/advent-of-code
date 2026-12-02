// https://adventofcode.com/2026/day/2
// var input = await File.ReadAllTextAsync("../sample.txt");
var input = await File.ReadAllTextAsync("../input.txt");

const int LapLength = 6;

var program = input.Trim();
var start = (Color: 'r', Distance: 0L);
var asWritten = program.Aggregate(start, (state, color) => MoveTo(state, color));

var rearranged = start;
var remaining = program.CountBy(color => color).ToDictionary();
while (remaining.Count > 0)
{
    var (color, count) = remaining.MaxBy(entry => StepsTo(rearranged.Color, entry.Key));
    // Each repeat takes a full lap, so this color stays the best choice until it runs out.
    rearranged = MoveTo(rearranged, color, count);
    remaining.Remove(color);
}

Console.WriteLine($"Part 1: {asWritten.Distance}");
Console.WriteLine($"Part 2: {rearranged.Distance}");

static int StepsTo(char from, char to)
{
    var offset = PositionOf(to) - PositionOf(from);
    return offset > 0 ? offset : LapLength + offset;
}

static (char Color, long Distance) MoveTo((char Color, long Distance) state, char next, int count = 1) =>
    (next, state.Distance + StepsTo(state.Color, next) + (count - 1L) * LapLength);

static int PositionOf(char color)
{
    var position = "roygbv".IndexOf(color);
    return position >= 0
        ? position
        : throw new FormatException($"Invalid color: '{color}'.");
}
