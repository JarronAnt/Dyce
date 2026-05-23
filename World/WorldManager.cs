using System.Numerics;

namespace VoxelWorld.World;

public sealed class WorldManager
{
    private readonly TerrainGenerator terrain;
    private readonly Dictionary<ChunkCoord, Chunk> chunks = new();

    public int LoadedChunkCount => chunks.Count;

    public WorldManager(int seed)
    {
        terrain = new TerrainGenerator(seed);
    }

    public void Update(Vector3 playerPos)
    {
        int cx = (int)MathF.Floor(playerPos.X / Chunk.Size);
        int cz = (int)MathF.Floor(playerPos.Z / Chunk.Size);

        const int radius = 4;

        for (int x = cx - radius; x <= cx + radius; x++)
        for (int z = cz - radius; z <= cz + radius; z++)
        {
            ChunkCoord coord = new(x, z);

            if (!chunks.ContainsKey(coord))
                chunks[coord] = new Chunk(coord, terrain);
        }
    }

    public void Draw()
    {
        foreach (var chunk in chunks.Values)
            chunk.Draw();
    }

    public float GetGroundHeight(float x, float z)
    {
        return terrain.Sample((int)MathF.Floor(x), (int)MathF.Floor(z)).Height;
    }

    public float GetSmoothedGroundHeight(float x, float z)
    {
        int x0 = (int)MathF.Floor(x);
        int z0 = (int)MathF.Floor(z);
        int x1 = x0 + 1;
        int z1 = z0 + 1;

        float tx = x - x0;
        float tz = z - z0;

        float h00 = terrain.Sample(x0, z0).Height;
        float h10 = terrain.Sample(x1, z0).Height;
        float h01 = terrain.Sample(x0, z1).Height;
        float h11 = terrain.Sample(x1, z1).Height;

        float hx0 = Lerp(h00, h10, tx);
        float hx1 = Lerp(h01, h11, tx);

        return Lerp(hx0, hx1, tz);
    }

    public Vector3 GetSpawnPosition()
    {
        float y = GetSmoothedGroundHeight(0, 0);
        return new Vector3(0f, y + 3f, 0f);
    }

    private static float Lerp(float a, float b, float t) => a + (b - a) * t;
}
