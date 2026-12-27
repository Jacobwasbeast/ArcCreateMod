using System;
using ArcCreate.Logistics.Tunnels;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Belts;

internal static class BeltTunnels
{
    internal static bool Stops(BeltBlockEntity belt, BeltItem item, float next, bool forward)
    {
        if (belt.Path.Slope != BeltSlope.Horizontal)
            return false;
        int from = (int)Math.Floor(item.Position);
        int to = (int)Math.Floor(next);
        if (!forward && next == 0.0f)
            to = -1;
        if (from == to)
            return false;
        TunnelBlockEntity entered = Find(belt, to);
        if (entered != null && !Split(belt, item, entered))
            return true;
        Direction movement = belt.MovementFacing;
        Find(belt, from)?.Flap(movement, false);
        entered?.Flap(movement.GetOpposite(), true);
        return false;
    }

    internal static TunnelBlockEntity Find(BeltBlockEntity belt, int segment)
    {
        return belt.Level.GetBlockEntity(belt.GetSegmentPos(segment).Above()) as TunnelBlockEntity;
    }

    private static bool Split(BeltBlockEntity belt, BeltItem item, TunnelBlockEntity tunnel)
    {
        Level level = belt.Level;
        BlockState state = level.GetBlockState(tunnel.Pos);
        if (item.Stack.GetCount() < 2 || !TunnelBlock.IsTunnel(state) || !TunnelBlock.ShapeOf(state).IsJunction ||
            TunnelBlock.AxisOf(state) != belt.MovementFacing.Axis)
            return true;
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
        {
            if (side.Axis == belt.MovementFacing.Axis || tunnel.FindFlap(side) == null)
                continue;
            BlockPos beside = tunnel.Pos.Below().Relative(side);
            if (!level.HasChunkAt(beside))
                return false;
            if (level.GetBlockEntity(beside) is not IBeltTarget target || !target.AcceptsFrom(side))
                continue;
            if (!target.CanReceive(side))
                return false;
            if (level.IsClientSide)
                continue;
            var part = new BeltItem(item.Stack.Split(1), level.Random);
            target.Receive(part, side);
            if (!part.Stack.IsEmpty())
            {
                item.Stack.Grow(1);
                return false;
            }

            tunnel.Flap(side, false);
            belt.MarkItemsChanged();
            if (item.Stack.GetCount() < 2)
                break;
        }

        return true;
    }
}
