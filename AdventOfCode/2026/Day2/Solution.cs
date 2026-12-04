namespace AdventOfCode.Y2026.Day2;

internal class Solution(string input) : ISolver(input)
{

    public override long SolvePartOne()
    {
        return CalculateDistance(_input);
    }

    public override long SolvePartTwo()
    {
        string optimized = "";

        var colorOccurrences = BuildColorOccurences(_input);
        char current = 'r';

        while(colorOccurrences.Any(s => s.Value > 0))
        {
            if (colorOccurrences[current] > 0)
            {
                optimized += new string(current, colorOccurrences[current]);
                colorOccurrences[current] = 0;
            }

            current = MaxDistanceMap[current].FirstOrDefault(c => colorOccurrences[c] > 0);
        }
        return CalculateDistance(optimized);
    }

    private static long CalculateDistance(string input)
    {
        long result = 0;
        var pattern = new ColorPattern();

        foreach(var c in input)
        {
            while(c != pattern.NextColor())
            {
                result++;
            }
            
            result++;
        }

        return result;
    }

    private readonly Dictionary<char, char[]> MaxDistanceMap = new()
    {
        {'r', ['r','v','b','g','y','o']},
        {'o', ['o','r','v','b','g','y']},
        {'y', ['y','o','r','v','b','g']},
        {'g', ['g','y','o','r','v','b']},
        {'b', ['b','g','y','o','r','v']},
        {'v', ['v','b','g','y','o','r']},
    };

    public static Dictionary<char, int> BuildColorOccurences(string input)
    {
        Dictionary<char, int> colorOccurrences = new()
        {
            {'r', 0},
            {'o', 0},
            {'y', 0},
            {'g', 0},
            {'b', 0},
            {'v', 0},
        };

        foreach (var c in input)
        {
            if (colorOccurrences.TryGetValue(c, out int value))
            {
                colorOccurrences[c] = ++value;
            }
        }

        return colorOccurrences;
    }

    class ColorPattern
    {
        private Queue<char> queue = new();

        public ColorPattern()
        {
            queue.Enqueue('o');
            queue.Enqueue('y');
            queue.Enqueue('g');
            queue.Enqueue('b');
            queue.Enqueue('v');
            queue.Enqueue('r');
        }

        public char NextColor()
        {
            var current = queue.Dequeue();
            queue.Enqueue(current);
            return current;
        }
    }
}