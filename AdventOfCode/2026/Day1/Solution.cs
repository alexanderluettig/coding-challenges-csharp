namespace AdventOfCode.Y2026.Day1;

internal class Solution(string input) : ISolver(input)
{

    public override long SolvePartOne()
    {
        var values = ResolveMap(_input);
        return values.OrderByDescending(s => s.Value).Take(3).Select(s => s.Key).Aggregate((a, b) => a * b);
    }

    public override long SolvePartTwo()
    {
        var values = ResolveMap(_input);
        return values.OrderBy(s => s.Value).Take(3).Select(s => s.Key).Aggregate((a, b) => a * b);
    }

    private static Dictionary<long, int> ResolveMap(string input)
    {
        Dictionary<long, int> values = [];

        foreach (var part in input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries))
        {
            if (string.IsNullOrWhiteSpace(part))
            {
                continue;
            }

            long key = long.Parse(part);

            if (values.TryGetValue(key, out int value))
            {
                values[key] = ++value;
            }
            else
            {
                values.Add(key, 1);
            }
        }

        return values;
    }
}