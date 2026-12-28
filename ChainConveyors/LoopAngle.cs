using System;
using ConsolesForever.Core;

namespace ArcCreate.ChainConveyors;

internal static class LoopAngle
{
    private const float FullTurn = 360.0f;
    private const float HalfTurn = 180.0f;

    internal static float Of(double x, double z) => (float)(Math.Atan2(x, z) * HalfTurn / Math.PI);

    internal static float Wrap(float angle)
    {
        angle %= FullTurn;
        return angle < 0.0f ? angle + FullTurn : angle;
    }

    internal static bool IsCrossed(float target, float before, float now, bool reversed)
    {
        int from = Math.Sign(GetDifference(target, before));
        int to = Math.Sign(GetDifference(target, now));
        return reversed ? from > to : from < to;
    }

    internal static Vec3 GetPoint(BlockPos conveyor, float angle, double radius, double height)
    {
        (double sin, double cos) = Math.SinCos(angle * Math.PI / HalfTurn);
        return new Vec3(conveyor.X + 0.5 + sin * radius, conveyor.Y + height, conveyor.Z + 0.5 + cos * radius);
    }

    internal static float GetDifference(float from, float to)
    {
        return ((to - from) % FullTurn + FullTurn + HalfTurn) % FullTurn - HalfTurn;
    }
}
