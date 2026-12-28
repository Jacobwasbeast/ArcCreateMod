using System;
using Arc.Api.Client.Rendering;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcCreate.Rendering;

internal static class Beams
{
    private const int SourceAlpha = 4;
    private const int OneMinusSourceAlpha = 5;
    private const float Steep = 0.99f;

    private static float s_x;
    private static float s_y;
    private static float s_z;

    internal static Vector3d FindCamera(WorldRenderContext context)
    {
        Entity camera = context.CameraEntity;
        float partialTicks = context.TickDelta();
        return new Vector3d(camera.XOld + (camera.X - camera.XOld) * partialTicks,
            camera.YOld + (camera.Y - camera.YOld) * partialTicks,
            camera.ZOld + (camera.Z - camera.ZOld) * partialTicks);
    }

    internal static BufferBuilder Begin(WorldRenderContext context, int color, int alpha)
    {
        return Begin(FindCamera(context), color, alpha);
    }

    internal static BufferBuilder Begin(Vector3d camera, int color, int alpha)
    {
        s_x = (float)camera.X;
        s_y = (float)camera.Y;
        s_z = (float)camera.Z;
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(SourceAlpha, OneMinusSourceAlpha);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.DisableTexture();
        GlStateManager.DisableLighting();
        GlStateManager.DisableCull();
        BufferBuilder buffer = Tesselator.GetInstance().Builder;
        buffer.Begin();
        buffer.SetColor(color, alpha);
        return buffer;
    }

    internal static void End()
    {
        Tesselator.GetInstance().End();
        GlStateManager.EnableCull();
        GlStateManager.EnableLighting();
        GlStateManager.EnableTexture();
        GlStateManager.DisableBlend();
    }

    internal static void AddPoint(BufferBuilder buffer, Vector3d point, float size)
    {
        double reach = size / 2.0;
        Add(buffer, Vec3.NewTemp(point.X, point.Y - reach, point.Z),
            Vec3.NewTemp(point.X, point.Y + reach, point.Z), size);
    }

    internal static void Add(BufferBuilder buffer, Vec3 from, Vec3 to, float width)
    {
        float x = (float)(to.X - from.X);
        float y = (float)(to.Y - from.Y);
        float z = (float)(to.Z - from.Z);
        float length = MathF.Sqrt(x * x + y * y + z * z);
        if (length == 0.0f)
            return;
        bool isSteep = Math.Abs(y) > Steep * length;
        float level = MathF.Sqrt(x * x + z * z);
        float reach = width / 2.0f;
        float sideX = isSteep ? reach : z / level * reach;
        float sideZ = isSteep ? 0.0f : -x / level * reach;
        float upX = (y * sideZ) / length;
        float upY = (z * sideX - x * sideZ) / length;
        float upZ = -(y * sideX) / length;
        float fromX = (float)from.X - s_x;
        float fromY = (float)from.Y - s_y;
        float fromZ = (float)from.Z - s_z;
        for (int face = 0; face < 4; face++)
        {
            (int sideA, int upA) = GetCorner(face);
            (int sideB, int upB) = GetCorner(face + 1);
            float firstX = fromX + sideX * sideA + upX * upA;
            float firstY = fromY + upY * upA;
            float firstZ = fromZ + sideZ * sideA + upZ * upA;
            float secondX = fromX + sideX * sideB + upX * upB;
            float secondY = fromY + upY * upB;
            float secondZ = fromZ + sideZ * sideB + upZ * upB;
            buffer.Vertex(firstX, firstY, firstZ);
            buffer.Vertex(firstX + x, firstY + y, firstZ + z);
            buffer.Vertex(secondX + x, secondY + y, secondZ + z);
            buffer.Vertex(secondX, secondY, secondZ);
        }
    }

    private static (int Side, int Up) GetCorner(int index)
    {
        index &= 3;
        return (index is 0 or 3 ? -1 : 1, index < 2 ? -1 : 1);
    }
}
