using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Kinetics;

internal static class GearRatios
{
    private const float LargeToSmall = -2.0f;
    private const float SmallToLarge = -0.5f;

    internal static float Between(KineticBlockEntity from, KineticBlockEntity to)
    {
        BlockState fromState = from.GetState();
        BlockState toState = to.GetState();
        if (fromState.GetBlock() is not KineticBlock fromBlock || toState.GetBlock() is not KineticBlock toBlock)
            return 0.0f;
        BlockPos offset = to.Pos - from.Pos;
        Direction direction = AxisMath.Straight(offset);
        if (direction != null && fromBlock.HasShaftTowards(fromState, direction) &&
            toBlock.HasShaftTowards(toState, direction.GetOpposite()))
            return AlongShaft(from, to, direction);
        float link = from.GetLinkRatio(to);
        return link != 0.0f ? link : BetweenCogs(fromBlock, fromState, toBlock, toState, offset);
    }

    private static float AlongShaft(KineticBlockEntity from, KineticBlockEntity to, Direction direction)
    {
        float arriving = to.GetShaftRatio(direction.GetOpposite());
        return arriving == 0.0f ? 0.0f : from.GetShaftRatio(direction) / arriving;
    }

    private static float BetweenCogs(KineticBlock from, BlockState fromState, KineticBlock to, BlockState toState,
        BlockPos offset)
    {
        if (from.Cog == CogSize.None || to.Cog == CogSize.None)
            return 0.0f;
        DirectionAxis fromAxis = from.GetRotationAxis(fromState);
        DirectionAxis toAxis = to.GetRotationAxis(toState);
        if (from.Cog == CogSize.Large && to.Cog == CogSize.Large)
            return BetweenLargeCogs(fromAxis, toAxis, offset);
        if (fromAxis != toAxis || AxisMath.Along(fromAxis, offset) != 0)
            return 0.0f;
        if (from.Cog == CogSize.Small && to.Cog == CogSize.Small)
            return AxisMath.Distance(offset) == 1 ? -1.0f : 0.0f;
        if (!IsDiagonal(fromAxis, offset))
            return 0.0f;
        return from.Cog == CogSize.Large ? LargeToSmall : SmallToLarge;
    }

    private static float BetweenLargeCogs(DirectionAxis from, DirectionAxis to, BlockPos offset)
    {
        if (from == to)
            return 0.0f;
        foreach (DirectionAxis axis in DirectionAxis.Values)
        {
            if (AxisMath.Along(axis, offset) != 0 != (axis == from || axis == to))
                return 0.0f;
        }

        return AxisMath.Along(from, offset) > 0 ^ AxisMath.Along(to, offset) > 0 ? -1.0f : 1.0f;
    }

    private static bool IsDiagonal(DirectionAxis axis, BlockPos offset)
    {
        foreach (DirectionAxis across in DirectionAxis.Values)
        {
            if (across != axis && System.Math.Abs(AxisMath.Along(across, offset)) != 1)
                return false;
        }

        return true;
    }
}
