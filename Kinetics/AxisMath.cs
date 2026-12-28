using ConsolesForever.Core;

namespace ArcCreate.Kinetics;

internal static class AxisMath
{
    internal static int Along(DirectionAxis axis, BlockPos offset) => axis.Id switch
    {
        DirectionAxisAxis.X => offset.X,
        DirectionAxisAxis.Y => offset.Y,
        _ => offset.Z
    };

    internal static int AcrossSum(DirectionAxis axis, BlockPos pos) => pos.X + pos.Y + pos.Z - Along(axis, pos);

    internal static int Distance(BlockPos offset)
    {
        return System.Math.Abs(offset.X) + System.Math.Abs(offset.Y) + System.Math.Abs(offset.Z);
    }

    internal static DirectionAxis Across(DirectionAxis axis, bool isFirst)
    {
        if (isFirst)
            return axis == DirectionAxis.X ? DirectionAxis.Y : DirectionAxis.X;
        return axis == DirectionAxis.Z ? DirectionAxis.Y : DirectionAxis.Z;
    }

    internal static Direction Positive(DirectionAxis axis) => Direction.Get(AxisDirection.Positive, axis);

    internal static Direction Turn(Direction direction, DirectionAxis around)
    {
        if (direction.Axis == around)
            return direction;
        if (around == DirectionAxis.Y)
            return direction.GetClockWise();
        if (around == DirectionAxis.X)
            return direction == Direction.North ? Direction.Down :
                direction == Direction.Down ? Direction.South :
                direction == Direction.South ? Direction.UP : Direction.North;
        return direction == Direction.UP ? Direction.East :
            direction == Direction.East ? Direction.Down :
            direction == Direction.Down ? Direction.West : Direction.UP;
    }

    internal static bool IsPositive(Direction direction)
    {
        return direction.StepX + direction.StepY + direction.StepZ > 0;
    }

    internal static Direction Straight(BlockPos offset)
    {
        foreach (Direction direction in Direction.Values)
        {
            int length = offset.X * direction.StepX + offset.Y * direction.StepY + offset.Z * direction.StepZ;
            if (length > 0 && length == Distance(offset))
                return direction;
        }

        return null;
    }
}
