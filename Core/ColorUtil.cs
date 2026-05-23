using Raylib_cs;

namespace VoxelWorld.Core;

public static class ColorUtil
{
    public static Color Multiply(Color color, float factor)
    {
        byte r = (byte)Math.Clamp((int)(color.R * factor), 0, 255);
        byte g = (byte)Math.Clamp((int)(color.G * factor), 0, 255);
        byte b = (byte)Math.Clamp((int)(color.B * factor), 0, 255);
        byte a = color.A;

        return new Color(r, g, b, a);
    }

    public static Color WithAlpha(Color color, byte alpha)
    {
        return new Color(color.R, color.G, color.B, alpha);
    }
}
