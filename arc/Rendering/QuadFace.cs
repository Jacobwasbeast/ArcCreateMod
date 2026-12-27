using System;
using ConsolesForever.Client.Renderer.Vertex;

namespace ArcCreate.Rendering;

internal static class QuadFace
{
    internal static bool SetNormal(BufferBuilder builder, (float X, float Y, float Z)[] corners)
    {
        (float X, float Y, float Z) a = Subtract(corners[2], corners[0]);
        (float X, float Y, float Z) b = Subtract(corners[3], corners[1]);
        float x = a.Y * b.Z - a.Z * b.Y;
        float y = a.Z * b.X - a.X * b.Z;
        float z = a.X * b.Y - a.Y * b.X;
        float length = MathF.Sqrt(x * x + y * y + z * z);
        if (length == 0.0f)
            return false;
        builder.SetNormal(x / length, y / length, z / length);
        return true;
    }

    private static (float X, float Y, float Z) Subtract((float X, float Y, float Z) a, (float X, float Y, float Z) b)
    {
        return (a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    }
}
