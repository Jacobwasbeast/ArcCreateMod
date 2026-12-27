using Arc.Api.Client.Rendering;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcCreate.Rendering;

internal static class BoxOutline
{
    private const int SourceAlpha = 4;
    private const int OneMinusSourceAlpha = 5;

    internal static void Draw(WorldRenderContext context, AABB box, int color, float width)
    {
        Entity camera = context.CameraEntity;
        float partialTicks = context.TickDelta();
        float x = (float)-(camera.XOld + (camera.X - camera.XOld) * partialTicks);
        float y = (float)-(camera.YOld + (camera.Y - camera.YOld) * partialTicks);
        float z = (float)-(camera.ZOld + (camera.Z - camera.ZOld) * partialTicks);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + (float)box.MinX, y + (float)box.MinY, z + (float)box.MinZ);
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(SourceAlpha, OneMinusSourceAlpha);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.DisableTexture();
        GlStateManager.DisableLighting();
        GlStateManager.DisableCull();
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        builder.Begin();
        builder.SetColor(color);
        AddEdges(builder, (float)(box.MaxX - box.MinX), (float)(box.MaxY - box.MinY), (float)(box.MaxZ - box.MinZ),
            width / 2.0f);
        builder.End();
        GlStateManager.EnableCull();
        GlStateManager.EnableLighting();
        GlStateManager.EnableTexture();
        GlStateManager.DisableBlend();
        GlStateManager.PopMatrix();
    }

    private static void AddEdges(BufferBuilder builder, float sizeX, float sizeY, float sizeZ, float reach)
    {
        for (int corner = 0; corner < 4; corner++)
        {
            float first = corner & 1;
            float second = corner >> 1;
            AddBar(builder, 0.0f, first * sizeY, second * sizeZ, sizeX, first * sizeY, second * sizeZ, reach);
            AddBar(builder, first * sizeX, 0.0f, second * sizeZ, first * sizeX, sizeY, second * sizeZ, reach);
            AddBar(builder, first * sizeX, second * sizeY, 0.0f, first * sizeX, second * sizeY, sizeZ, reach);
        }
    }

    private static void AddBar(BufferBuilder builder, float minX, float minY, float minZ, float maxX, float maxY,
        float maxZ, float reach)
    {
        minX -= reach;
        minY -= reach;
        minZ -= reach;
        maxX += reach;
        maxY += reach;
        maxZ += reach;
        AddLevel(builder, minX, minZ, maxX, maxZ, minY);
        AddLevel(builder, minX, minZ, maxX, maxZ, maxY);
        AddWall(builder, minX, minZ, maxX, minZ, minY, maxY);
        AddWall(builder, minX, maxZ, maxX, maxZ, minY, maxY);
        AddWall(builder, minX, minZ, minX, maxZ, minY, maxY);
        AddWall(builder, maxX, minZ, maxX, maxZ, minY, maxY);
    }

    private static void AddLevel(BufferBuilder builder, float minX, float minZ, float maxX, float maxZ, float y)
    {
        builder.Vertex(minX, y, minZ);
        builder.Vertex(maxX, y, minZ);
        builder.Vertex(maxX, y, maxZ);
        builder.Vertex(minX, y, maxZ);
    }

    private static void AddWall(BufferBuilder builder, float fromX, float fromZ, float toX, float toZ, float minY,
        float maxY)
    {
        builder.Vertex(fromX, minY, fromZ);
        builder.Vertex(toX, minY, toZ);
        builder.Vertex(toX, maxY, toZ);
        builder.Vertex(fromX, maxY, fromZ);
    }
}
