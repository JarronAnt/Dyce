using System.Numerics;

namespace VoxelWorld.World;

public sealed class WorldManager
{
    private readonly TerrainGenerator terrain;
    private readonly Dictionary<ChunkCoord, Chunk> chunks = new();

    public int RenderDistance { get; set; } = 4;
    public int LoadedChunkCount => chunks.Count;

    public WorldManager(int seed)
    {
        terrain = new TerrainGenerator(seed);
    }

    public void Update(Vector3 playerPosition)
    {
        int centerChunkX = (int)MathF.Floor(playerPosition.X / Chunk.Size);
        int centerChunkZ = (int)MathF.Floor(playerPosition.Z / Chunk.Size);

        for (int x = centerChunkX - RenderDistance; x <= centerChunkX + RenderDistance; x++)
        for (int z = centerChunkZ - RenderDistance; z <= centerChunkZ + RenderDistance; z++)
        {
            var coord = new ChunkCoord(x, z);

            if (!chunks.ContainsKey(coord))
            {
                var chunk = new Chunk(coord);
                chunk.Generate(terrain);
                chunks.Add(coord, chunk);
            }
        }
    }

    public void Draw()
    {
        foreach (Chunk chunk in chunks.Values)
            chunk.Draw();
    }

    public float GetGroundHeight(float worldX, float worldZ)
    {
        return terrain.SampleColumn((int)MathF.Floor(worldX), (int)MathF.Floor(worldZ)).Height;
    }

    public Vector3 GetSpawnPosition()
    {
        int ground = terrain.SampleColumn(0, 0).Height;
        return new Vector3(0.5f, ground + 2f, 0.5f);
    }
}
