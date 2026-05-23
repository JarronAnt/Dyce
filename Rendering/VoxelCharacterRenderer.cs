using Raylib_cs;
using System.Numerics;

namespace VoxelWorld.Rendering;

public static class VoxelCharacterRenderer
{
    public static void Draw(Vector3 feetPosition, float yaw, float walkBlend, bool running, bool grounded)
    {
        float time = (float)Raylib.GetTime();
        float animSpeed = running ? 14f : 10f;
        float swing = MathF.Sin(time * animSpeed) * 0.18f * walkBlend;

        Vector3 p = feetPosition;

        Color shirt = new Color(92, 124, 214, 255);
        Color pants = new Color(56, 60, 74, 255);
        Color skin = new Color(231, 194, 160, 255);

        Raylib.DrawCubeV(p + new Vector3(0f, 1.10f, 0f), new Vector3(0.80f, 0.98f, 0.45f), shirt);
        Raylib.DrawCubeV(p + new Vector3(0f, 2.00f, 0f), new Vector3(0.66f, 0.66f, 0.66f), skin);

        Raylib.DrawCubeV(p + new Vector3(-0.58f, 1.15f + swing, 0f), new Vector3(0.22f, 0.78f, 0.22f), skin);
        Raylib.DrawCubeV(p + new Vector3(0.58f, 1.15f - swing, 0f), new Vector3(0.22f, 0.78f, 0.22f), skin);

        Raylib.DrawCubeV(p + new Vector3(-0.18f, 0.35f - swing, 0f), new Vector3(0.24f, 0.80f, 0.24f), pants);
        Raylib.DrawCubeV(p + new Vector3(0.18f, 0.35f + swing, 0f), new Vector3(0.24f, 0.80f, 0.24f), pants);
    }
}
