using System.Collections.Generic;
using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Rendering;
using ArcCreate.Stock.Networks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Rendering.Stock;

internal static class NetworkOutline
{
    private const int DarkColour = 0x708DAD;
    private const int BrightColour = 0x90ADCD;
    private const int BlinkTicks = 8;
    private const float Width = 1.0f / 32.0f;
    private const double Inset = 1.0 / 128.0;
    private const double Range = 64.0;

    private static readonly HashSet<StockNodeBlockEntity> s_nodes = new();
    private static readonly List<AABB> s_boxes = new();

    internal static void Register()
    {
        ClientBlockEntityEvents.BlockEntityLoad.Register((entity, level) =>
        {
            if (entity is StockNodeBlockEntity node)
                s_nodes.Add(node);
        });
        ClientBlockEntityEvents.BlockEntityUnload.Register((entity, level) =>
        {
            if (entity is StockNodeBlockEntity node)
                s_nodes.Remove(node);
        });
        WorldRenderEvents.AfterEntities.Register(Draw);
    }

    internal static int GetColour(LocalPlayer player)
    {
        return player.Level.GetGameTime() / BlinkTicks % 2 == 0 ? DarkColour : BrightColour;
    }

    internal static long FindHeld(LocalPlayer player)
    {
        ItemInstance held = player.GetMainHandItem();
        return held.IsEmpty() ? NetworkTag.None : NetworkTag.Read(held);
    }

    private static void Draw(WorldRenderContext context)
    {
        if (context.CameraEntity is not LocalPlayer player || s_nodes.Count == 0 ||
            FindHeld(player) is not (not NetworkTag.None and var network))
            return;
        int colour = GetColour(player);
        foreach (StockNodeBlockEntity node in s_nodes)
        {
            if (node.Network != network || node.Removed || node.Level != player.Level ||
                node.Pos.DistSqr(player.X, player.Y, player.Z) > Range * Range)
                continue;
            BlockState state = node.Level.GetBlockState(node.Pos);
            s_boxes.Clear();
            state.GetBlock().GetOutlineAABBs(state, node.Level, node.Pos, s_boxes);
            foreach (AABB box in s_boxes)
                BoxOutline.Draw(context, box.Grow(-Inset, -Inset, -Inset), colour, Width);
        }
    }
}
