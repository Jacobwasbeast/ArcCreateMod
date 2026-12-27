using System;
using Arc.Api.Client.Rendering;
using ArcCreate.Crafters;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering;

internal static class CrafterEdgeOutline
{
    private const int Color = 0xFFFFFF;
    private const float Width = 1.0f / 48.0f;
    private const double Reach = CrafterEdges.Reach;
    private const double Lift = 1.0 / 256.0;

    internal static void Register() => WorldRenderEvents.BlockOutline.Register(Draw);

    private static bool Draw(WorldRenderContext context, HitResult hit)
    {
        if (hit == null || hit.Type != HitResultType.Block ||
            context.CameraEntity is not Player player || player.IsSneaking() ||
            player.GetMainHandItem().GetItem() != CreateMod.Wrench)
            return true;
        Level level = context.World();
        BlockPos pos = hit.AsBlockPos;
        if (level.GetBlockState(pos).GetBlock() is not CrafterBlock)
            return true;
        Direction edge = CrafterEdges.Find(level, pos, hit.Direction, (float)(hit.Location.X - pos.X),
            (float)(hit.Location.Y - pos.Y), (float)(hit.Location.Z - pos.Z));
        if (edge != null)
            BoxOutline.Draw(context, GetStrip(pos, hit.Direction, edge), Color, Width);
        return true;
    }

    private static AABB GetStrip(BlockPos pos, Direction side, Direction edge)
    {
        (double minX, double maxX) = GetSpan(pos.X, side.StepX, edge.StepX);
        (double minY, double maxY) = GetSpan(pos.Y, side.StepY, edge.StepY);
        (double minZ, double maxZ) = GetSpan(pos.Z, side.StepZ, edge.StepZ);
        return AABB.NewTemp(minX, minY, minZ, maxX, maxY, maxZ);
    }

    private static (double Min, double Max) GetSpan(int from, int side, int edge)
    {
        double border = from + Math.Max(side + edge, 0);
        if (side != 0)
            return (border + side * Lift, border + side * Lift);
        return edge != 0 ? (border - Reach, border + Reach) : (from, from + 1.0);
    }
}
