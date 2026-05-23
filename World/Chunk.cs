using Raylib_cs;
using System.Numerics;

namespace VoxelWorld.World;

public sealed class Chunk
{
    public const int Size = 16;

    private readonly ChunkCoord coord;
    private readonly ColumnSample[,] blocks =
        new ColumnSample[Size, Size];

    public Chunk(
        ChunkCoord coord,
        TerrainGenerator terrain
    )
    {
        this.coord = coord;

        Generate(terrain);
    }

    private void Generate(TerrainGenerator terrain)
    {
        int ox = coord.X * Size;
        int oz = coord.Z * Size;

        for (int x = 0; x < Size; x++)
        {
            for (int z = 0; z < Size; z++)
            {
                blocks[x, z] =
                    terrain.Sample(
                        ox + x,
                        oz + z
                    );
            }
        }
    }

    public void Draw()
    {
        int ox = coord.X * Size;
        int oz = coord.Z * Size;

        for (int x = 0; x < Size; x++)
        {
            for (int z = 0; z < Size; z++)
            {
                var sample = blocks[x, z];

                Vector3 pos = new(
                    ox + x + 0.5f,
                    sample.Height / 2f,
                    oz + z + 0.5f
                );

                Vector3 size = new(
                    1,
                    sample.Height,
                    1
                );

                Raylib.DrawCubeV(
                    pos,
                    size,
                    sample.Color
                );
            }
        }
    }
}

public readonly record struct ChunkCoord(
    int X,
    int Z
);
