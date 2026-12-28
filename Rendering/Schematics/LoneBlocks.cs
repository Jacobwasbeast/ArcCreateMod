using System.Collections.Generic;
using ArcCreate.Rendering.Contraptions;
using ArcCreate.Schematics.Templates;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Schematics;

internal static class LoneBlocks
{
    internal const int NoList = -1;
    private const int MostLists = 64;
    private static readonly BlockPos s_size = new(1, 1, 1);
    private static readonly Dictionary<BlockState, int> s_lists = new();
    private static bool s_isStale;

    internal static void Reload() => s_isStale = true;

    internal static int Find(Level level, BlockState state)
    {
        if (s_isStale || s_lists.Count >= MostLists)
            Clear();
        if (!s_lists.TryGetValue(state, out int list))
        {
            list = Record(level, state);
            s_lists.Add(state, list);
        }

        return list;
    }

    private static void Clear()
    {
        foreach (int list in s_lists.Values)
            if (list != NoList)
                GlStateManager.DeleteLists(list, 1);
        s_lists.Clear();
        s_isStale = false;
    }

    private static int Record(Level level, BlockState state)
    {
        var template = new SchematicTemplate(s_size, new[] { Blocks.Air.DefaultBlockState, state });
        template.Set(BlockPos.Zero, 1);
        var lone = new SchematicLevel(level, template,
            new SchematicPlacement(BlockPos.Zero, Rotation.None, Mirror.None));
        int list = GlStateManager.GenLists(1);
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        GlStateManager.NewList(list, 0);
        builder.Begin();
        bool drew = new BlockRenderer(lone).TesselateInWorld(state, BlockPos.Zero, null, null);
        VertexShading.UseLighting(builder, 0);
        builder.End();
        GlStateManager.EndList(list);
        if (drew)
            return list;
        GlStateManager.DeleteLists(list, 1);
        return NoList;
    }
}
