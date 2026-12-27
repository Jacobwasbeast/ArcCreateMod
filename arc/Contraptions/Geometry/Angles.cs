using System;

namespace ArcCreate.Contraptions.Geometry;

internal static class Angles
{
    private const float FullTurn = 360.0f;
    private const float HalfTurn = 180.0f;
    private const float Tolerance = 1.0E-5f;

    internal static float Shortest(float from, float to)
    {
        float difference = (to - from) % FullTurn;
        if (difference >= HalfTurn)
            return difference - FullTurn;
        return difference < -HalfTurn ? difference + FullTurn : difference;
    }

    internal static float ShortestTowards(float from, float to, float hint)
    {
        float difference = Shortest(from, to);
        bool isOpposite = Math.Abs(Math.Abs(difference) - HalfTurn) < Tolerance;
        return isOpposite && Math.Sign(difference) != Math.Sign(hint)
            ? difference + FullTurn * Math.Sign(hint)
            : difference;
    }

    internal static float Between(float from, float to, float share)
    {
        return share == 1.0f ? to : from + Shortest(from, to) * share;
    }

    internal static float Wrap(float angle) => angle < 0.0f ? angle + FullTurn : angle;
}
