using System.Text;

namespace Lib.Datastructures;

public class Map<T> where T : notnull
{
    public int Width { get; }
    public int Height { get; }
    private T[,] Data { get; init; }
    private readonly T _defaultValue;

    public Map(T defaultValue, int width, int height)
    {
        Width = width;
        Height = height;
        _defaultValue = defaultValue;

        Data = new T[height, width];
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                Data[y, x] = _defaultValue;
            }
        }
    }

    public Map(T defaultValue, T[,] data)
    {
        Width = data.GetLength(1);
        Height = data.GetLength(0);
        _defaultValue = defaultValue;

        Data = data;
    }

    public Map(T defaultValue, IEnumerable<IEnumerable<T>> data)
    {
        Width = data.First().Count();
        Height = data.Count();
        _defaultValue = defaultValue;

        Data = new T[Height, Width];
        var y = 0;
        foreach (var row in data)
        {
            var x = 0;
            foreach (var item in row)
            {
                Data[y, x] = item;
                x++;
            }

            y++;
        }
    }

    public Map<T> RotateRight()
    {
        var rotatedMap = new Map<T>(_defaultValue, Height, Width);

        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                rotatedMap[Height - y - 1, x] = Data[y, x];
            }
        }

        return rotatedMap;
    }

    public IEnumerable<Point2D<T>> Each()
    {
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                yield return new Point2D<T>(x, y, this[x, y]);
            }
        }
    }

    public IEnumerable<Point2D<T>> Row(int row)
    {
        for (var x = 0; x < Width; x++)
        {
            yield return new Point2D<T>(x, row, this[x, row]);
        }
    }

    public IEnumerable<Point2D<T>> Column(int column)
    {
        for (var y = 0; y < Height; y++)
        {
            yield return new Point2D<T>(column, y, this[column, y]);
        }
    }

    public Map<T> RotateLeft()
    {
        var rotatedMap = new Map<T>(_defaultValue, Height, Width);

        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                rotatedMap[y, Width - x - 1] = Data[y, x];
            }
        }

        return rotatedMap;
    }

    public Map<T> FlipHorizontal()
    {
        var flippedMap = new Map<T>(_defaultValue, Width, Height);

        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                flippedMap[x, y] = Data[y, Width - x - 1];
            }
        }

        return flippedMap;
    }

    public Map<T> FlipVertical()
    {
        var flippedMap = new Map<T>(_defaultValue, Width, Height);

        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                flippedMap[x, y] = Data[Height - y - 1, x];
            }
        }

        return flippedMap;
    }

    public Map<T> Transpose()
    {
        var transposedMap = new Map<T>(_defaultValue, Height, Width);

        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                transposedMap[y, x] = Data[y, x];
            }
        }

        return transposedMap;
    }

    public IEnumerable<Point2D<T>> Find(T item)
    {
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                if (Data[y, x].Equals(item))
                {
                    yield return new Point2D<T>(x, y, item);
                }
            }
        }
    }

    public bool TryGet(Vector2d point, out Point2D<T> item)
    {
        if (point.X < 0 || point.X >= Width || point.Y < 0 || point.Y >= Height)
        {
            item = new Point2D<T>(point.X, point.Y, _defaultValue);
            return false;
        }

        item = new Point2D<T>(point.X, point.Y, Data[(int)point.Y, (int)point.X]);
        return true;
    }

    public Map<T> Copy()
    {
        var copy = new Map<T>(_defaultValue, Width, Height);

        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                copy[x, y] = Data[y, x];
            }
        }

        return copy;
    }

    #region Operator Overloads
    public T this[int x, int y]
    {
        get => Data[y, x];
        set => Data[y, x] = value;
    }

    public T this[Vector2d point]
    {
        get => Data[(int)point.Y, (int)point.X];
        set => Data[(int)point.Y, (int)point.X] = value;
    }

    public T[] this[int index]
    {
        get => Enumerable.Range(0, Width).Select(x => Data[index, x]).ToArray();
        set => Enumerable.Range(0, Width).ToList().ForEach(x => Data[index, x] = value[x]);
    }

    public static bool operator ==(Map<T> left, Map<T> right)
    {
        if (left.Width != right.Width || left.Height != right.Height)
        {
            return false;
        }

        for (var y = 0; y < left.Height; y++)
        {
            for (var x = 0; x < left.Width; x++)
            {
                if (!left[x, y].Equals(right[x, y]))
                {
                    return false;
                }
            }
        }

        return true;
    }

    public static bool operator !=(Map<T> left, Map<T> right)
    {
        return !(left == right);
    }

    public override bool Equals(object? obj)
    {
        if (obj is Map<T> map)
        {
            return this == map;
        }

        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Width, Height, Data, _defaultValue);
    }

    public override string ToString()
    {
        var sb = new StringBuilder();
        for (var y = 0; y < Height; y++)
        {
            sb.AppendLine(string.Join(" ", this[y]));
        }

        return sb.ToString();
    }
    #endregion
}