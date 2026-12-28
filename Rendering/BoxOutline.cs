using System;
using System.Collections.Generic;
using Arc.Api.Client.Rendering;
using ArcCreate.Rendering.Outlines;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering;

internal static class BoxOutline
{
    private static readonly List<AABB> s_boxes = new();

    internal static void DrawBlock(WorldRenderContext context, Level level, BlockPos pos, int color, float width)
    {
        BlockState state = level.GetBlockState(pos);
        s_boxes.Clear();
        state.GetBlock().GetOutlineAABBs(state, level, pos, s_boxes);
        if (s_boxes.Count == 0)
            return;
        AABB bounds = s_boxes[0];
        foreach (AABB box in s_boxes)
            bounds = AABB.NewTemp(Math.Min(bounds.MinX, box.MinX), Math.Min(bounds.MinY, box.MinY),
                Math.Min(bounds.MinZ, box.MinZ), Math.Max(bounds.MaxX, box.MaxX), Math.Max(bounds.MaxY, box.MaxY),
                Math.Max(bounds.MaxZ, box.MaxZ));
        Draw(context, bounds, color, width);
    }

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

    internal static void AddEdges(BufferBuilder builder, float sizeX, float sizeY, float sizeZ, float reach)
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
