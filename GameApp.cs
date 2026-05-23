using Raylib_cs;
using VoxelWorld.Entities;
using VoxelWorld.Rendering;
using VoxelWorld.World;

namespace VoxelWorld;

public sealed class GameApp : IDisposable
{
    private readonly WorldManager world;
    private readonly Player player;
    private Camera3D camera;

    public GameApp()
    {
        Raylib.SetConfigFlags(
            ConfigFlags.ResizableWindow |
            ConfigFlags.Msaa4xHint
        );

        Raylib.InitWindow(1600, 900, "Voxel World");
        Raylib.SetTargetFPS(120);
        Raylib.DisableCursor();

        world = new WorldManager(1337);
        player = new Player(world.GetSpawnPosition());
        camera = player.BuildCamera(world);
    }

    public void Run()
    {
        while (!Raylib.WindowShouldClose())
        {
            float dt = Raylib.GetFrameTime();

            world.Update(player.Position);
            player.Update(dt, world, Raylib.GetMouseDelta());
            camera = player.BuildCamera(world);

            Draw();
        }
    }

    private void Draw()
    {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(new Color(140, 200, 255, 255));

        Raylib.BeginMode3D(camera);

        world.Draw();

        VoxelCharacterRenderer.Draw(
            player.Position,
            player.FacingYaw,
            player.MoveBlend,
            player.IsRunning,
            player.IsGrounded
        );

        Raylib.EndMode3D();

        Raylib.DrawRectangle(16, 16, 760, 110, new Color(0, 0, 0, 120));
        Raylib.DrawText("WASD move | Space jump | Shift run | Mouse look", 28, 28, 20, Color.White);
        Raylib.DrawText($"Position: {player.Position.X:0.0}, {player.Position.Y:0.0}, {player.Position.Z:0.0}", 28, 56, 20, Color.White);
        Raylib.DrawText($"Facing: {player.FacingYaw:0.00}  |  Camera: {player.CameraYaw:0.00}  |  Chunks: {world.LoadedChunkCount}", 28, 82, 20, Color.White);

        Raylib.EndDrawing();
    }

    public void Dispose()
    {
        Raylib.CloseWindow();
    }
}
