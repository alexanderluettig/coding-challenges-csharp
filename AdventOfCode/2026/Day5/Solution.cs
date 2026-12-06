using System.Text.RegularExpressions;

namespace AdventOfCode.Y2026.Day5;

internal class Solution(string input) : ISolver(input)
{

    public override long SolvePartOne()
    {
        return 11.Op("[/4]");
    }

    public override long SolvePartTwo()
    {
        long result = 0;

        return result;
    }
}

public static partial class LongExtensions
{
    public static int Op(this int value, string operation)
    {
        return operation[1..^1] switch
        {
            string op when Regex.IsMatch(op, @"^\d$") => int.Parse(value.ToString() + op),
            string op when Regex.IsMatch(op, @"\*\d$") => value * int.Parse(op[1..]),
            string op when Regex.IsMatch(op, @"\/\d$") => value / int.Parse(op[1..]),
            string op when ReplacingRegex.IsMatch(op) => int.Parse(value.ToString().Replace(op.Split("->")[0], op.Split("->")[1])),
            string op when op == "bksp" => int.TryParse(value.ToString().TrimLastCharacters(1), out var result) ? result : 0,
            string op when op == "oct" => int.Parse(Convert.ToString(value, 8)),
            _ => -1
        };
    }

    [GeneratedRegex(@"^\d->\d$")]
    private static partial Regex ReplacingRegex { get; }
}