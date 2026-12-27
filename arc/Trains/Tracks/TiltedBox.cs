using System;
using ArcCreate.Contraptions.Geometry;

namespace ArcCreate.Trains.Tracks;

internal sealed class TiltedBox
{
    private readonly Vector3d _along;
    private readonly Vector3d _up;
    private readonly Vector3d _across;

    internal TiltedBox(Vector3d centre, Vector3d along, Vector3d up, Vector3d halfSize)
    {
        Centre = centre;
        _along = along;
        _up = up;
        _across = up.Cross(along);
        HalfSize = halfSize;
    }

    internal Vector3d Centre { get; }
    internal Vector3d HalfSize { get; }

    internal Vector3d GetCorner(int index)
    {
        return Centre + _across * ((index & 1) == 0 ? -HalfSize.X : HalfSize.X) +
               _up * ((index & 2) == 0 ? -HalfSize.Y : HalfSize.Y) +
               _along * ((index & 4) == 0 ? -HalfSize.Z : HalfSize.Z);
    }

    internal double? FindEntry(Vector3d from, Vector3d to)
    {
        Vector3d start = ToLocal(from - Centre);
        Vector3d end = ToLocal(to - Centre);
        double enter = 0.0;
        double leave = 1.0;
        return Cut(start.X, end.X, HalfSize.X, ref enter, ref leave) &&
               Cut(start.Y, end.Y, HalfSize.Y, ref enter, ref leave) &&
               Cut(start.Z, end.Z, HalfSize.Z, ref enter, ref leave)
            ? enter
            : null;
    }

    private static bool Cut(double start, double end, double reach, ref double enter, ref double leave)
    {
        double distance = end - start;
        if (distance == 0.0)
            return Math.Abs(start) <= reach;
        double first = (-reach - start) / distance;
        double second = (reach - start) / distance;
        enter = Math.Max(enter, Math.Min(first, second));
        leave = Math.Min(leave, Math.Max(first, second));
        return enter <= leave;
    }

    private Vector3d ToLocal(Vector3d vector)
    {
        return new Vector3d(vector.Dot(_across), vector.Dot(_up), vector.Dot(_along));
    }
}
