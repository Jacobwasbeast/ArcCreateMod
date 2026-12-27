using Arc.Api.Client.Rendering;
using ArcCreate.Rendering.Outlines;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal static class BoxOutline
{
    internal static void Draw(WorldRenderContext context, AABB box, int color, float width)
    {
        using var scope = new OutlineScope(context, box.MinX, box.MinY, box.MinZ);
        GlStateManager.DisableTexture();
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        builder.Begin();
        builder.SetColor(color);
        AddEdges(builder, (float)(box.MaxX - box.MinX), (float)(box.MaxY - box.MinY), (float)(box.MaxZ - box.MinZ),
            width / 2.0f);
        builder.End();
        GlStateManager.EnableTexture();
    }

    private static void AddEdges(BufferBuilder builder, float sizeX, float sizeY, float sizeZ, float reach)
    {
        for (int corner = 0; corner < 4; corner++)
        {
            float first = corner & 1;
            float second = corner >> 1;
            OutlineBars.Add(builder, 0.0f, first * sizeY, second * sizeZ, sizeX, first * sizeY, second * sizeZ, reach);
            OutlineBars.Add(builder, first * sizeX, 0.0f, second * sizeZ, first * sizeX, sizeY, second * sizeZ, reach);
            OutlineBars.Add(builder, first * sizeX, second * sizeY, 0.0f, first * sizeX, second * sizeY, sizeZ, reach);
        }
    }
}
