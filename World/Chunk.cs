using Raylib_cs;
using System.Numerics;

namespace VoxelWorld.World;

public readonly record struct ChunkCoord(int X, int Z);

public sealed class Chunk
{
    public const int Size = 16;

    public ChunkCoord Coord { get; }

    private readonly ColumnSample[,] columns = new ColumnSample[Size, Size];

    public Chunk(ChunkCoord coord)
    {
        Coord = coord;
    }

    public void Generate(TerrainGenerator terrain)
    {
        int originX = Coord.X * Size;
        int originZ = Coord.Z * Size;

        for (int x = 0; x < Size; x++)
        for (int z = 0; z < Size; z++)
        {
            columns[x, z] = terrain.SampleColumn(originX + x, originZ + z);
        }
    }

    public void Draw()
    {
        int originX = Coord.X * Size;
        int originZ = Coord.Z * Size;

        for (int x = 0; x < Size; x++)
        for (int z = 0; z < Size; z++)
        {
            ColumnSample sample = columns[x, z];
            Vector3 terrainCenter = new(originX + x + 0.5f, sample.Height * 0.5f, originZ + z + 0.5f);
            Vector3 terrainSize = new(1f, sample.Height, 1f);
            Raylib.DrawCubeV(terrainCenter, terrainSize, sample.TopColor);
        }
    }
}
