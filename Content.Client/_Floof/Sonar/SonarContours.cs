using System.Numerics;

namespace Content.Client._Floof.Sonar;

public readonly record struct ContourSegment(Vector2 A, Vector2 B, bool Major);

public sealed class SonarContours
{
    private static readonly (int, int)[][] Cases =
    {
        new (int, int)[0],
        new[] { (3, 0) },
        new[] { (0, 1) },
        new[] { (3, 1) },
        new[] { (1, 2) },
        new (int, int)[0],
        new[] { (0, 2) },
        new[] { (3, 2) },
        new[] { (2, 3) },
        new[] { (0, 2) },
        new (int, int)[0],
        new[] { (1, 2) },
        new[] { (3, 1) },
        new[] { (0, 1) },
        new[] { (3, 0) },
        new (int, int)[0],
    };

    private static readonly (int, int)[] SaddleJoined = { (0, 1), (2, 3) };
    private static readonly (int, int)[] SaddleSplit = { (3, 0), (1, 2) };

    private readonly List<ContourSegment> _segments = new();
    private readonly float[] _corners = new float[4];
    private readonly Vector2[] _points = new Vector2[4];
    private float[] _samples = Array.Empty<float>();

    private (int X, int Y, int Width, int Height, float Cell, float Interval, int Major)? _key;

    public IReadOnlyList<ContourSegment> Segments => _segments;

    public void Invalidate()
    {
        _key = null;
    }

    public bool Update(Box2 area, float cell, float interval, int major, Func<Vector2, float?> sample)
    {
        var x = (int) MathF.Floor(area.Left / cell);
        var y = (int) MathF.Floor(area.Bottom / cell);
        var width = (int) MathF.Ceiling(area.Right / cell) - x;
        var height = (int) MathF.Ceiling(area.Top / cell) - y;
        var key = (x, y, width, height, cell, interval, major);

        if (_key == key)
            return false;

        _key = key;
        Sample(x, y, width, height, cell, sample);
        Trace(x, y, width, height, cell, interval, major);
        return true;
    }

    private void Sample(int x, int y, int width, int height, float cell, Func<Vector2, float?> sample)
    {
        var count = (width + 1) * (height + 1);
        if (_samples.Length < count)
            _samples = new float[count];

        for (var j = 0; j <= height; j++)
        {
            for (var i = 0; i <= width; i++)
            {
                var position = new Vector2((x + i) * cell, (y + j) * cell);
                _samples[j * (width + 1) + i] = sample(position) ?? float.NaN;
            }
        }
    }

    private void Trace(int x, int y, int width, int height, float cell, float interval, int major)
    {
        _segments.Clear();
        var corners = _corners;
        var points = _points;

        for (var j = 0; j < height; j++)
        {
            for (var i = 0; i < width; i++)
            {
                var row = j * (width + 1);
                corners[0] = _samples[row + i];
                corners[1] = _samples[row + i + 1];
                corners[2] = _samples[row + width + 1 + i + 1];
                corners[3] = _samples[row + width + 1 + i];

                var min = MathF.Min(MathF.Min(corners[0], corners[1]), MathF.Min(corners[2], corners[3]));
                var max = MathF.Max(MathF.Max(corners[0], corners[1]), MathF.Max(corners[2], corners[3]));
                if (float.IsNaN(min) || float.IsNaN(max))
                    continue;

                var origin = new Vector2((x + i) * cell, (y + j) * cell);
                var first = (int) MathF.Floor(min / interval) + 1;
                var last = (int) MathF.Floor(max / interval);

                for (var level = first; level <= last; level++)
                {
                    var iso = level * interval;
                    var index = 0;
                    for (var c = 0; c < 4; c++)
                    {
                        if (corners[c] >= iso)
                            index |= 1 << c;
                    }

                    points[0] = origin + new Vector2(Lerp(corners[0], corners[1], iso), 0f) * cell;
                    points[1] = origin + new Vector2(1f, Lerp(corners[1], corners[2], iso)) * cell;
                    points[2] = origin + new Vector2(Lerp(corners[3], corners[2], iso), 1f) * cell;
                    points[3] = origin + new Vector2(0f, Lerp(corners[0], corners[3], iso)) * cell;

                    var edges = Cases[index];
                    if (index is 5 or 10)
                    {
                        var center = (corners[0] + corners[1] + corners[2] + corners[3]) / 4f;
                        edges = (index == 5) == (center >= iso) ? SaddleJoined : SaddleSplit;
                    }

                    var isMajor = major > 0 && level % major == 0;
                    foreach (var (a, b) in edges)
                    {
                        _segments.Add(new ContourSegment(points[a], points[b], isMajor));
                    }
                }
            }
        }
    }

    private static float Lerp(float from, float to, float iso)
    {
        var delta = to - from;
        return delta == 0f ? 0.5f : Math.Clamp((iso - from) / delta, 0f, 1f);
    }
}
