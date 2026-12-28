using ArcCreate.Logistics.Filters;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Logistics.Funnels;

internal static class FunnelFilterSlots
{
    private const float FlatPitch = 90.0f;
    private const float SlantedPitch = -22.5f;

    internal static FilterSlot? Find(BlockState state, Direction side)
    {
        Direction facing = BaseFunnelBlock.FindFacing(state);
        if (state.GetBlock() is BeltFunnelBlock)
            return FindOnBelt(BeltFunnelBlock.ShapeOf(state), facing, side);
        if (facing.Axis != DirectionAxis.Y)
            return side == facing ? new FilterSlot(side, 12.2f, 8.55f, SlantedPitch) : null;
        return side.Axis == DirectionAxis.Y
            ? null
            : new FilterSlot(side, facing == Direction.Down ? 14.0f : 2.0f, 15.5f, 0.0f);
    }

    private static FilterSlot? FindOnBelt(FunnelShape shape, Direction facing, Direction side)
    {
        if (shape == FunnelShape.Extended)
            return side == Direction.UP ? new FilterSlot(facing, 15.5f, 13.0f, FlatPitch, true) : null;
        if (side != facing)
            return null;
        return shape == FunnelShape.Retracted
            ? new FilterSlot(side, 13.0f, 7.5f, 0.0f)
            : new FilterSlot(side, 12.0f, 8.675f, SlantedPitch);
    }
}
