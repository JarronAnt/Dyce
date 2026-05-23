using Raylib_cs;
using System.Numerics;

namespace VoxelWorld.Rendering;

public static class VoxelCharacterRenderer
{
    public static void Draw(
        Vector3 pos,
        float facingYaw,
        float moveBlend,
        bool running,
        bool grounded
    )
    {
        float t = (float)Raylib.GetTime();
        float speed = running ? 14f : 9f;

        float walkCycle = t * speed;
        float swing = MathF.Sin(walkCycle) * 0.45f * moveBlend;
        float bob = grounded ? MathF.Abs(MathF.Sin(walkCycle)) * 0.08f * moveBlend : 0f;
        float idleBreath = MathF.Sin(t * 2.0f) * 0.03f;

        Vector3 basePos = pos + new Vector3(0f, bob, 0f);

        Color shirt = new Color(92, 124, 214, 255);
        Color pants = new Color(56, 60, 74, 255);
        Color skin = new Color(231, 194, 160, 255);
        Color boots = new Color(74, 53, 40, 255);

        float torsoLean = moveBlend * 0.04f;
        float headBob = idleBreath + bob * 0.35f;

        DrawBodyPart(basePos + new Vector3(0f, 1.08f, 0f), new Vector3(0.82f, 0.96f, 0.46f), shirt);
        DrawBodyPart(basePos + new Vector3(0f, 2.02f + headBob, 0f), new Vector3(0.66f, 0.66f, 0.66f), skin);

        DrawBodyPart(basePos + new Vector3(-0.58f, 1.18f + swing, 0f), new Vector3(0.22f, 0.80f, 0.22f), skin);
        DrawBodyPart(basePos + new Vector3(0.58f, 1.18f - swing, 0f), new Vector3(0.22f, 0.80f, 0.22f), skin);

        DrawBodyPart(basePos + new Vector3(-0.18f, 0.34f - swing, 0f), new Vector3(0.24f, 0.84f, 0.24f), pants);
        DrawBodyPart(basePos + new Vector3(0.18f, 0.34f + swing, 0f), new Vector3(0.24f, 0.84f, 0.24f), pants);

        DrawBodyPart(basePos + new Vector3(-0.18f, -0.03f - swing, 0.02f), new Vector3(0.28f, 0.12f, 0.36f), boots);
        DrawBodyPart(basePos + new Vector3(0.18f, -0.03f + swing, 0.02f), new Vector3(0.28f, 0.12f, 0.36f), boots);

        Raylib.DrawCubeWiresV(basePos + new Vector3(0f, 1.08f, 0f), new Vector3(0.82f, 0.96f, 0.46f), new Color(0, 0, 0, 50));
        Raylib.DrawCubeWiresV(basePos + new Vector3(0f, 2.02f + headBob, 0f), new Vector3(0.66f, 0.66f, 0.66f), new Color(0, 0, 0, 50));
    }

    private static void DrawBodyPart(Vector3 pos, Vector3 size, Color color)
    {
        Raylib.DrawCubeV(pos, size, color);
    }
}
