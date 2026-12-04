using System.Numerics;
using Lib;

namespace AdventOfCode.Y2026.Day3;

internal class Solution(string input) : ISolver(input)
{

    public override long SolvePartOne()
    {
        var map = new Map<char>('.', _input.Split(Environment.NewLine).Select(l => l.ToCharArray()));
        long result = 0;

        foreach (var p in map.Each().Where(x => x.Value == '#'))
        {
            // First corner is p
            // Check second corners in the same row
            IEnumerable<(Point2D<char> point, int distance)> candidates = map.Row(p.Y).Where(c => c.X > p.X && c.Value == '#').Select(c => (c, c.X - p.X));

            // Check third corner in the same column
            candidates = candidates.SelectMany(c => map.Column(c.point.X).Where(nc => nc.Y > c.point.Y && nc.Value == '#' && nc.Y - c.point.Y == c.distance).Select(nc => (nc, nc.Y - c.point.Y)));

            // Check fourth corner with same x as p
            candidates = candidates.SelectMany(c => map.Row(c.point.Y).Where(nc => nc.X < c.point.X && nc.Value == '#' && c.point.X - nc.X == c.distance).Select(nc => (nc, c.distance)));

            // We could remove . rows/columns because they have no impact on the result;
            result += candidates.SelectMany(c => map.Column(c.point.X).Where(nc => nc.Y == p.Y && nc.Value == '#')).Count();
        }

        return result;
    }

    public override long SolvePartTwo()
    {
        var map = new Map<char>('.', _input.Split(Environment.NewLine).Select(l => l.ToCharArray()));
        long result = 0;

        foreach (var a in map.Each().Where(x => x.Value == '#'))
        {
            foreach(var b in map.Each().Where(x => x.Value == '#' && x.X > a.X && x.Y >= a.Y))
            {
                var c_pos = CalculateCorner(a.Position,b.Position);

                if (!map.TryGet(c_pos, out var c) || c.Value != '#')
                {
                    continue;
                }

                var d_pos = CalculateCorner(b.Position, c.Position);

                if (!map.TryGet(d_pos, out var d) || d.Value != '#')
                {
                    continue;
                }

                result++;
            }
        }

        return result;
    }

    private Vector2d CalculateCorner(Vector2d a, Vector2d b)
    {
        var direction = b - a;
        return new Vector2d(b.X - direction.Y, b.Y + direction.X);
    }
}