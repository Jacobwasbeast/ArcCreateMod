using ArcCreate.Logistics.Filters;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Redstone.Detectors;

internal static class DetectorSlots
{
    private const float Depth = 15.5f;

    internal static FilterSlot? Find(BlockState state, Direction side, bool hasSlotBelow)
    {
        Direction facing = DetectorBlock.FacingOf(state);
        if (!IsOpen(DetectorBlock.TargetOf(state), facing, side, hasSlotBelow))
            return null;
        Direction bottom = Direction.Down;
        if (side.Axis == DirectionAxis.Y)
            bottom = side == Direction.UP ? facing.GetOpposite() : Direction.North;
        return FilterSlot.Centred(side, Depth, bottom);
    }

    private static bool IsOpen(Direction target, Direction facing, Direction side, bool hasSlotBelow)
    {
        if (side == target)
            return false;
        if (side == target.GetOpposite())
            return true;
        if (target.Axis != DirectionAxis.Y)
            return side == Direction.UP || side == Direction.Down && hasSlotBelow;
        if (hasSlotBelow)
            return side.Axis == facing.GetClockWise().Axis;
        return side == (target == Direction.UP ? facing.GetOpposite() : facing);
    }
}
