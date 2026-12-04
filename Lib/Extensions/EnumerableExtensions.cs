namespace Lib.Extensions;

public static class EnumerableExtensions
{
    public static IEnumerable<IEnumerable<T>> SplitRoundRobinFast<T>(this IEnumerable<T> source, int n)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(n);
        ArgumentNullException.ThrowIfNull(source);

        var buckets = new List<T>[n];
        for (int i = 0; i < n; i++)
        {
            buckets[i] = [];
        }

        int index = 0;
        foreach (var item in source)
        {
            buckets[index % n].Add(item);
            index++;
        }

        return buckets;
    }
}