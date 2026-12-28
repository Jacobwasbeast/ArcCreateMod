using System;
using ArcCreate.Logistics.Filters;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Logistics.Tunnels;

internal static class BrassTunnelSlots
{
    private const float FilterHeight = 13.0f;
    private const float FilterDepth = 15.5f;
    private const float ModeReach = 0.25f;

    internal static FilterSlot? Find(BlockState state, Direction side)
    {
        return side.Axis != DirectionAxis.Y && TunnelBlock.IsOpen(state, side)
            ? new FilterSlot(side, FilterHeight, FilterDepth, 0.0f)
            : null;
    }

    internal static bool IsMode(Direction side, float x, float z)
    {
        return side == Direction.UP && Math.Abs(x - 0.5f) < ModeReach && Math.Abs(z - 0.5f) < ModeReach;
    }
}
