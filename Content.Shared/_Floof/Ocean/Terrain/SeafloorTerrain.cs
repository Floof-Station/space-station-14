using System.Numerics;
using Robust.Shared.Noise;

namespace Content.Shared._Floof.Ocean.Terrain;

public sealed class SeafloorTerrain
{
    private readonly SeafloorTerrainPrototype _proto;
    private readonly FastNoiseLite _noise;

    public SeafloorTerrain(int seed, SeafloorTerrainPrototype proto)
    {
        _proto = proto;

        _noise = new FastNoiseLite(seed);
        _noise.SetNoiseType(FastNoiseLite.NoiseType.OpenSimplex2);
        _noise.SetFractalType(FastNoiseLite.FractalType.FBm);
        _noise.SetFractalOctaves(proto.Octaves);
        _noise.SetFrequency(1f / proto.Period);
    }

    public float GetOffset(Vector2 position)
    {
        var distance = position.Length();
        var fade = SmoothStep(distance / _proto.FadeRadius);
        var noise = _noise.GetNoise(position.X, position.Y) * _proto.Amplitude;

        return (distance * _proto.Slope + noise) * fade;
    }

    private static float SmoothStep(float x)
    {
        x = Math.Clamp(x, 0f, 1f);
        return x * x * (3f - 2f * x);
    }
}
