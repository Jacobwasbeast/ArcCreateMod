using System;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Belts;

internal sealed class BeltPath
{
    internal const int MaxLength = 20;

    internal BeltPath(BlockState state)
    {
        Facing = HorizontalKineticBlock.FacingOf(state);
        Slope = BeltBlock.SlopeOf(state);
        IsPositive = AxisMath.IsPositive(Facing);
        Step = Slope == BeltSlope.Vertical
            ? new BlockPos(0, IsPositive ? 1 : -1, 0)
            : new BlockPos(Facing.StepX, Slope.Rise, Facing.StepZ);
    }

    internal Direction Facing { get; }
    internal BeltSlope Slope { get; }
    internal BlockPos Step { get; }
    internal bool IsPositive { get; }
    internal bool AlongX => Facing.Axis == DirectionAxis.X;

    internal float GetHeight(float position, int length)
    {
        return position < 0.5f ? 0.0f : Slope.Rise * (Math.Min(position, length - 0.5f) - 0.5f);
    }

    internal bool IsOnSlope(float position, int length)
    {
        return Slope.IsDiagonal && position >= 0.5f && position <= length - 0.5f;
    }

    internal Vec3 GetPoint(BlockPos start, float position, int length)
    {
        float along = position - 0.5f;
        return new Vec3(start.X + 0.5 + Facing.StepX * along, start.Y + 0.5 + GetHeight(position, length),
            start.Z + 0.5 + Facing.StepZ * along);
    }
}
