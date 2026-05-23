using Raylib_cs;

namespace VoxelWorld.World;

public enum BiomeType
{
    Ocean,
    Plains,
    Forest,
    Desert,
    Mountain,
    Snow
}

public readonly record struct ColumnSample(
    int Height,
    BiomeType Biome,
    Color Color
);

public sealed class TerrainGenerator
{
    private readonly int seed;

    public TerrainGenerator(int seed)
    {
        this.seed = seed;
    }

    public ColumnSample Sample(int x, int z)
    {
        float h =
            Noise(x * 0.01f, z * 0.01f) * 12f +
            Noise(x * 0.04f, z * 0.04f) * 3f;

        int height = (int)(22 + h);

        height = Math.Clamp(height, 3, 60);

        BiomeType biome;

        if (height < 18)
            biome = BiomeType.Ocean;
        else if (height > 48)
            biome = BiomeType.Snow;
        else if (height > 40)
            biome = BiomeType.Mountain;
        else
        {
            float moisture =
                Noise(x * 0.005f + 1000,
                      z * 0.005f + 1000);

            if (moisture < -0.2f)
                biome = BiomeType.Desert;
            else if (moisture > 0.25f)
                biome = BiomeType.Forest;
            else
                biome = BiomeType.Plains;
        }

        return new ColumnSample(
            height,
            biome,
            BiomeColor(biome)
        );
    }

    private Color BiomeColor(BiomeType biome)
    {
        return biome switch
        {
            BiomeType.Ocean => new Color(50, 90, 200, 255),
            BiomeType.Plains => new Color(95, 180, 80, 255),
            BiomeType.Forest => new Color(40, 120, 50, 255),
            BiomeType.Desert => new Color(220, 205, 120, 255),
            BiomeType.Mountain => new Color(130, 130, 130, 255),
            BiomeType.Snow => new Color(240, 240, 240, 255),
            _ => Color.Magenta
        };
    }

    private float Noise(float x, float y)
    {
        return MathF.Sin(x + seed) * MathF.Cos(y + seed);
    }
}
