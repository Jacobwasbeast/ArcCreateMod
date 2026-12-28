using System;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;

namespace ArcCreate.Trains.Curves;

internal static class CurveMath
{
    private const double Tolerance = 1.0E-5;

    internal static bool IsZero(double value) => Math.Abs(value) < Tolerance;

    internal static (double First, double Second)? Intersect(Vector3d first, Vector3d second, Vector3d firstAxis,
        Vector3d secondAxis, DirectionAxis plane)
    {
        first = Flatten(first, plane);
        second = Flatten(second, plane);
        firstAxis = Flatten(firstAxis, plane);
        secondAxis = Flatten(secondAxis, plane);
        double cross = firstAxis.X * secondAxis.Z - firstAxis.Z * secondAxis.X;
        if (IsZero(cross))
            return null;
        Vector3d between = second - first;
        return ((between.X * secondAxis.Z - between.Z * secondAxis.X) / cross,
            (between.X * firstAxis.Z - between.Z * firstAxis.X) / cross);
    }

    internal static (double First, double Second)? IntersectWithin(Vector3d firstStart, Vector3d firstEnd,
        Vector3d secondStart, Vector3d secondEnd)
    {
        Vector3d first = firstEnd - firstStart;
        Vector3d second = secondEnd - secondStart;
        return Intersect(firstStart, secondStart, first.Normalize(), second.Normalize(), DirectionAxis.Y) is
               { First: >= 0.0, Second: >= 0.0 } crossing && crossing.First <= first.Length &&
               crossing.Second <= second.Length
            ? crossing
            : null;
    }

    internal static Vector3d Lerp(double at, Vector3d from, Vector3d to) => from + (to - from) * at;

    internal static Vector3d Bezier(Vector3d from, Vector3d to, Vector3d fromHandle, Vector3d toHandle, double at)
    {
        Vector3d middle = Lerp(at, fromHandle, toHandle);
        Vector3d first = Lerp(at, Lerp(at, from, fromHandle), middle);
        return Lerp(at, first, Lerp(at, middle, Lerp(at, toHandle, to)));
    }

    internal static Vector3d BezierSlope(Vector3d from, Vector3d to, Vector3d fromHandle, Vector3d toHandle, double at)
    {
        double square = at * at;
        return from * (-3.0 * square + 6.0 * at - 3.0) + fromHandle * (9.0 * square - 12.0 * at + 3.0) +
               toHandle * (-9.0 * square + 6.0 * at) + to * (3.0 * square);
    }

    internal static Vector3d Slerp(double at, Vector3d from, Vector3d to)
    {
        double angle = Math.Acos(Math.Clamp(from.Dot(to), -1.0, 1.0));
        double sine = Math.Sin(angle);
        return IsZero(sine)
            ? from
            : from * (Math.Sin((1.0 - at) * angle) / sine) + to * (Math.Sin(at * angle) / sine);
    }

    private static Vector3d Flatten(Vector3d vector, DirectionAxis plane)
    {
        if (plane == DirectionAxis.X)
            return new Vector3d(vector.Y, 0.0, vector.Z);
        return plane == DirectionAxis.Z ? new Vector3d(vector.X, 0.0, vector.Y) : vector;
    }
}
