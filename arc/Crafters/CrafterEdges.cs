using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Crafters;

internal static class CrafterEdges
{
    internal const float Reach = 3.0f / 16.0f;

    internal static Direction Find(Level level, BlockPos pos, Direction side, float hitX, float hitY, float hitZ)
    {
        Direction facing = HorizontalKineticBlock.FacingOf(level.GetBlockState(pos));
        if (side == facing || IsHidden(level, pos, side))
            return null;
        foreach (Direction towards in Direction.Values)
            if (towards.Axis != side.Axis && towards.Axis != facing.Axis &&
                GetDistance(towards, hitX, hitY, hitZ) <= Reach && CanJoin(level, pos.Relative(towards), facing) &&
                !IsHidden(level, pos.Relative(towards), side))
                return towards;
        return null;
    }

    private static float GetDistance(Direction towards, float hitX, float hitY, float hitZ)
    {
        float along = towards.Axis == DirectionAxis.X ? hitX : towards.Axis == DirectionAxis.Y ? hitY : hitZ;
        return AxisMath.IsPositive(towards) ? 1.0f - along : along;
    }

    private static bool CanJoin(Level level, BlockPos pos, Direction facing)
    {
        BlockState state = level.GetBlockState(pos);
        return state.GetBlock() is CrafterBlock && HorizontalKineticBlock.FacingOf(state) == facing;
    }

    private static bool IsHidden(Level level, BlockPos pos, Direction side)
    {
        BlockPos before = pos.Relative(side);
        BlockState state = level.GetBlockState(before);
        return state.GetBlock().GetBlockFaceShape(level, state, before, side.GetOpposite()) == BlockFaceShape.Solid;
    }
}
