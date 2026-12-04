namespace AdventOfCode.Y2026.Day4;

internal class Solution(string input) : ISolver(input)
{

    public override long SolvePartOne()
    {
        long result = 0;

        foreach (var barcode in _input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries))
        {
            if (IsSingleValue(barcode))
            {
                result++;
                continue;
            }

            for (var i = 2; i <= barcode.Length; i++)
            {
                if (barcode.SplitRoundRobinFast(i).All(IsSingleValue))
                {
                    result += i;
                    break;
                }
            }
        }

        return result;
    }

    public override long SolvePartTwo()
    {
        long result = 0;

        var barcode = _input.Replace(Environment.NewLine, "");

        for (var i = 2; i <= barcode.Length; i++)
        {
            if (barcode.SplitRoundRobinFast(i).All(IsSingleValue))
            {
                result += i;
                break;
            }
        }

        return result;
    }

    private static bool IsSingleValue(IEnumerable<char> barcode)
    {
        var counter = BuildCountDictionary(barcode);

        return barcode.Where(c => c != '?').Distinct().Count() <= 1;
    }

    private static Dictionary<char, int> BuildCountDictionary(IEnumerable<char> input)
    {
        Dictionary<char, int> values = [];

        foreach (var key in input)
        {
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