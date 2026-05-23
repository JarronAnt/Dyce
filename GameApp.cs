using Raylib_cs;
using System.Numerics;
using VoxelWorld.Entities;
using VoxelWorld.Rendering;
using VoxelWorld.World;

namespace VoxelWorld;

public sealed class GameApp : IDisposable
{
    private const int WindowWidth = 1600;
    private const int WindowHeight = 900;

    private readonly WorldManager world;
    private readonly Player player;
    private Camera3D camera;

    public GameApp()
    {
        Raylib.SetConfigFlags(
            ConfigFlags.ResizableWindow |
            ConfigFlags.Msaa4xHint
        );

        Raylib.InitWindow(WindowWidth, WindowHeight, "Voxel World");

        Raylib.SetTargetFPS(120);
        Raylib.DisableCursor();

        world = new WorldManager(seed: 1337);
        player = new Player(world.GetSpawnPosition());

        camera = player.BuildCamera();
    }

    public void Run()
    {
        while (!Raylib.WindowShouldClose())
        {
            float dt = Raylib.GetFrameTime();

            Vector2 mouseDelta = Raylib.GetMouseDelta();

            world.Update(player.Position);

            player.Update(dt, world, mouseDelta);

            camera = player.BuildCamera();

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
            player.Yaw,
            player.MoveBlend,
            player.IsRunning,
            player.IsGrounded
        );

        Raylib.EndMode3D();

        Raylib.DrawRectangle(
            16,
            16,
            620,
            94,
            new Color(0, 0, 0, 120)
        );

        Raylib.DrawText(
            "WASD move | Space jump | Shift run | Mouse camera",
            28,
            28,
            20,
            Color.White
        );

        Raylib.DrawText(
            $"Position: {player.Position.X:0.0}, {player.Position.Y:0.0}, {player.Position.Z:0.0}",
            28,
            56,
            20,
            Color.White
        );

        Raylib.DrawText(
            $"Loaded chunks: {world.LoadedChunkCount}",
            28,
            80,
            20,
            Color.White
        );

        Raylib.EndDrawing();
    }

    public void Dispose()
    {
        Raylib.CloseWindow();
    }
}
