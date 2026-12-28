using ArcCreate.Logistics.Filters;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Redstone.Links;

internal static class LinkSlots
{
    private const float Depth = 3.01f;
    private const float Spread = 2.5f;
    private const float Reach = 3.0f / 16.0f;

    internal static FilterSlot Get(BlockState state, bool isFirst)
    {
        Direction facing = RedstoneLinkBlock.FacingOf(state);
        Direction towardsFirst = Direction.UP;
        if (facing.Axis == DirectionAxis.Y)
            towardsFirst = facing == Direction.UP ? Direction.South : Direction.North;
        return FilterSlot.Centred(facing, Depth, facing.Axis == DirectionAxis.Y ? Direction.North : Direction.Down)
            .Moved(towardsFirst, isFirst ? Spread : -Spread);
    }

    internal static bool? FindHit(BlockState state, float x, float y, float z)
    {
        float first = Get(state, true).DistanceSqrTo(x, y, z);
        float second = Get(state, false).DistanceSqrTo(x, y, z);
        if (System.Math.Min(first, second) >= Reach * Reach)
            return null;
        return first < second;
    }
}
