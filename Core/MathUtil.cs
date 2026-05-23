using System.Numerics;

namespace VoxelWorld.Core;

public static class MathUtil
{
    public static float Clamp01(float value) => Math.Clamp(value, 0f, 1f);

    public static float Repeat(float value, float size)
    {
        return value - MathF.Floor(value / size) * size;
    }

    public static Vector3 Flatten(Vector3 v)
    {
        v.Y = 0f;
        return v;
    }
}
