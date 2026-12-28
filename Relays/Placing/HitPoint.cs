using ArcCreate.Kinetics;
using ConsolesForever.Core;

namespace ArcCreate.Relays.Placing;

internal readonly record struct HitPoint(float X, float Y, float Z)
{
    private const float Middle = 0.5f;
    private const float ShaftRadius = 3.016f / 16.0f;

    internal float ReachTowards(Direction side)
    {
        return side.StepX * (X - Middle) + side.StepY * (Y - Middle) + side.StepZ * (Z - Middle);
    }

    internal Direction FindNearestAlong(DirectionAxis axis)
    {
        Direction positive = AxisMath.Positive(axis);
        return ReachTowards(positive) >= 0.0f ? positive : positive.GetOpposite();
    }

    internal Direction FindNearestAcross(DirectionAxis axis)
    {
        Direction first = FindNearestAlong(AxisMath.Across(axis, true));
        Direction second = FindNearestAlong(AxisMath.Across(axis, false));
        return ReachTowards(first) >= ReachTowards(second) ? first : second;
    }

    internal bool IsOnShaft(DirectionAxis axis) => ReachTowards(FindNearestAcross(axis)) <= ShaftRadius;
}
