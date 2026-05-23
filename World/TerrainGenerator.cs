using Raylib_cs;

namespace VoxelWorld.World;

public enum BiomeType
{
    Ocean,
    Beach,
    Plains,
    Forest,
    Desert,
    Mountain,
    Snow
}

public readonly record struct ColumnSample(int Height, BiomeType Biome, Color TopColor);

public sealed class TerrainGenerator
{
    public const int WaterLevel = 22;

    private readonly int seed;

    public TerrainGenerator(int seed)
    {
        this.seed = seed;
    }

    public ColumnSample SampleColumn(int worldX, int worldZ)
    {
        float continent = Fbm(worldX * 0.0022f, worldZ * 0.0022f, seed, 4, 2.0f, 0.5f);
        float mountain = Fbm(worldX * 0.0100f + 1000, worldZ * 0.0100f - 1000, seed + 101, 5, 2.0f, 0.5f);
        float detail = Fbm(worldX * 0.0350f - 250, worldZ * 0.0350f + 250, seed + 202, 2, 2.0f, 0.5f);
        float moisture = Fbm(worldX * 0.0080f + 900, worldZ * 0.0080f + 900, seed + 303, 4, 2.0f, 0.5f);

        int height = (int)MathF.Round(18f + continent * 10f + MathF.Max(0f, mountain - 0.35f) * 28f + detail * 2f);
        height = Math.Clamp(height, 1, 70);

        float heat = Math.Clamp(
            1f - (height / 80f) + Fbm(worldX * 0.006f - 600, worldZ * 0.006f + 600, seed + 404, 3, 2.0f, 0.5f) * 0.15f,
            0f,
            1f);

        BiomeType biome = DetermineBiome(height, moisture, heat);
        Color top = GetTopColor(biome, height);

        return new ColumnSample(height, biome, top);
    }

    private static BiomeType DetermineBiome(int height, float moisture, float heat)
    {
        if (height <= WaterLevel - 2)
            return BiomeType.Ocean;

        if (height <= WaterLevel + 1)
            return BiomeType.Beach;

        if (height > 58 && heat < 0.48f)
            return BiomeType.Snow;

        if (height > 48)
            return BiomeType.Mountain;

        if (moisture < 0.28f)
            return BiomeType.Desert;

        if (moisture > 0.66f)
            return BiomeType.Forest;

        return BiomeType.Plains;
    }

    private static Color GetTopColor(BiomeType biome, int height)
    {
        return biome switch
        {
            BiomeType.Ocean => new Color(42, 86, 165, 255),
            BiomeType.Beach => new Color(218, 202, 136, 255),
            BiomeType.Plains => new Color(94, 168, 72, 255),
            BiomeType.Forest => new Color(58, 132, 62, 255),
            BiomeType.Desert => new Color(214, 191, 116, 255),
            BiomeType.Mountain => new Color(122, 122, 128, 255),
            BiomeType.Snow => new Color(236, 242, 248, 255),
            _ => new Color(120, 120, 120, 255)
        };
    }

    private static float Fbm(float x, float z, int seed, int octaves, float lacunarity, float gain)
    {
        float amplitude = 0.5f;
        float frequency = 1f;
        float sum = 0f;
        float norm = 0f;

        for (int i = 0; i < octaves; i++)
        {
            sum += ValueNoise(x * frequency, z * frequency, seed + i * 17) * amplitude;
            norm += amplitude;
            amplitude *= gain;
            frequency *= lacunarity;
        }

        return norm > 0f ? sum / norm : 0f;
    }

    private static float ValueNoise(float x, float z, int seed)
    {
        int x0 = (int)MathF.Floor(x);
        int z0 = (int)MathF.Floor(z);

        float tx = x - x0;
        float tz = z - z0;

        float a = Hash01(x0, z0, seed);
        float b = Hash01(x0 + 1, z0, seed);
        float c = Hash01(x0, z0 + 1, seed);
        float d = Hash01(x0 + 1, z0 + 1, seed);

        float u = tx * tx * (3f - 2f * tx);
        float v = tz * tz * (3f - 2f * tz);

        float x1 = Lerp(a, b, u);
        float x2 = Lerp(c, d, u);
        return Lerp(x1, x2, v) * 2f - 1f;
    }

    private static float Hash01(int x, int z, int seed)
    {
        unchecked
        {
            uint n = (uint)(x * 374761393) ^ (uint)(z * 668265263) ^ (uint)(seed * 1442695041);
            n ^= n >> 13;
            n *= 1274126177u;
            n ^= n >> 16;
            return n / (float)uint.MaxValue;
        }
    }

    private static float Lerp(float a, float b, float t) => a + (b - a) * t;
}
