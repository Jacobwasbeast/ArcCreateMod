using ArcCreate.Kinetics;
using ArcCreate.Regulators;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Relays.Placing;

internal static class CogwheelPlacement
{
    internal static PlacementSpot? Find(Level level, BlockPos pos, HitPoint hit, CogwheelBlock placed)
    {
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() is not KineticBlock target)
            return null;
        DirectionAxis axis = target.GetRotationAxis(state);
        if (target is SpeedControllerBlock && placed.Cog == CogSize.Large)
            return Check(level, pos.Above(), AxisMath.Turn(AxisMath.Positive(axis), DirectionAxis.Y).Axis, placed);
        if (target.Cog == CogSize.None)
            return ShaftPlacement.Find(level, pos, hit, placed);
        if (hit.IsOnShaft(axis))
            return null;
        if (target.Cog != placed.Cog)
            return FindDiagonal(level, pos, hit, axis, target.Cog, placed);
        return placed.Cog == CogSize.Small
            ? FindBeside(level, pos, hit, axis, placed)
            : FindUpright(level, pos, hit, axis, placed);
    }

    private static PlacementSpot? FindBeside(Level level, BlockPos pos, HitPoint hit, DirectionAxis axis,
        CogwheelBlock placed)
    {
        PlacementSpot? best = null;
        float furthest = float.MinValue;
        foreach (Direction side in Direction.Values)
        {
            if (side.Axis == axis || hit.ReachTowards(side) <= furthest ||
                Check(level, pos.Relative(side), axis, placed) is not { } spot)
                continue;
            best = spot;
            furthest = hit.ReachTowards(side);
        }

        return best;
    }

    private static PlacementSpot? FindUpright(Level level, BlockPos pos, HitPoint hit, DirectionAxis axis,
        CogwheelBlock placed)
    {
        BlockPos over = pos.Relative(hit.FindNearestAlong(axis));
        PlacementSpot? best = null;
        float furthest = float.MinValue;
        foreach (Direction side in Direction.Values)
        {
            if (side.Axis == axis || hit.ReachTowards(side) <= furthest ||
                Check(level, over.Relative(side), side.Axis, placed) is not { } spot)
                continue;
            best = spot;
            furthest = hit.ReachTowards(side);
        }

        return best;
    }

    private static PlacementSpot? FindDiagonal(Level level, BlockPos pos, HitPoint hit, DirectionAxis axis,
        CogSize target, CogwheelBlock placed)
    {
        Direction closest = hit.FindNearestAcross(axis);
        Direction side = hit.FindNearestAlong(AxisMath.Turn(closest, axis).Axis);
        BlockPos beside = pos.Relative(closest);
        return FindFitting(level, beside.Relative(side), axis, target, placed) ??
               FindFitting(level, beside.Relative(side.GetOpposite()), axis, target, placed);
    }

    private static PlacementSpot? FindFitting(Level level, BlockPos pos, DirectionAxis axis, CogSize target,
        CogwheelBlock placed)
    {
        return CogwheelBlock.Fits(level, pos, axis, target) ? Check(level, pos, axis, placed) : null;
    }

    private static PlacementSpot? Check(Level level, BlockPos pos, DirectionAxis axis, CogwheelBlock placed)
    {
        return PlacementAid.IsFree(level, pos) && CogwheelBlock.Fits(level, pos, axis, placed.Cog)
            ? new PlacementSpot(pos, placed.GetState(axis))
            : null;
    }
}
