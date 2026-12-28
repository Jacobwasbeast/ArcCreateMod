using System;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;

namespace ArcCreate.Trains.Curves;

internal sealed class CurveShape
{
    internal const double RailLift = 3.0 / 16.0;

    private const int LengthSamples = 16;
    private const double SegmentsPerBlock = 2.0;
    private const double BoundsMargin = 1.375;
    private const double FullTurn = 2.0 * Math.PI;
    private const double ShortestShift = 1.2;
    private const double WidestShift = 3.0;
    private const double DefaultHandleShare = 1.0 / 3.0;

    private static readonly Vector3d s_up = new(0.0, 1.0, 0.0);

    private readonly Vector3d _from;
    private readonly Vector3d _to;
    private readonly Vector3d _fromNormal;
    private readonly Vector3d _toNormal;
    private readonly Vector3d _fromHandle;
    private readonly Vector3d _toHandle;
    private readonly double[] _steps;

    internal CurveShape(CurveEnd first, CurveEnd second)
    {
        _from = first.Start;
        _to = second.Start;
        _fromNormal = first.Normal;
        _toNormal = second.Normal;
        Vector3d fromAxis = first.Axis.Normalize();
        Vector3d toAxis = second.Axis.Normalize();
        (double handle, Radius) = FindHandle(_from, _to, fromAxis, toAxis);
        _fromHandle = _from + fromAxis * handle;
        _toHandle = _to + toAxis * handle;
        Length = Measure();
        Segments = (int)(Length * SegmentsPerBlock);
        _steps = new double[Segments + 1];
        Bounds = FindSteps();
    }

    internal double Length { get; }
    internal double Radius { get; }
    internal int Segments { get; }
    internal AABB Bounds { get; }

    internal double GetSegmentStart(int segment)
    {
        return segment >= Segments ? 1.0 : segment * _steps[segment] / Segments;
    }

    internal double GetSegmentCentre(int segment)
    {
        return Math.Clamp((segment + 0.5) * _steps[segment] / Segments, 0.0, 1.0);
    }

    internal Vector3d GetPosition(double at) => CurveMath.Bezier(_from, _to, _fromHandle, _toHandle, at);

    internal double Advance(double at, double distance)
    {
        return at + distance / (GetSlope(at).Length / Length);
    }

    internal CurvePoint GetPoint(double at)
    {
        Vector3d along = GetSlope(at).Normalize();
        Vector3d up = _fromNormal == _toNormal ? _fromNormal : CurveMath.Slerp(at, _fromNormal, _toNormal);
        Vector3d across = up.Cross(along).Normalize();
        return new CurvePoint(GetPosition(at), along, along.Cross(across), across);
    }

    private Vector3d GetSlope(double at) => CurveMath.BezierSlope(_from, _to, _fromHandle, _toHandle, at);

    private double Measure()
    {
        double length = 0.0;
        Vector3d previous = _from;
        for (int i = 1; i <= LengthSamples; i++)
        {
            Vector3d next = GetPosition(i / (double)LengthSamples);
            length += (next - previous).Length;
            previous = next;
        }

        return length;
    }

    private AABB FindSteps()
    {
        _steps[0] = 1.0;
        Vector3d least = _from;
        Vector3d most = _from;
        Vector3d previous = _from;
        double covered = 0.0;
        for (int i = 1; i <= Segments; i++)
        {
            double at = i / (double)Segments;
            Vector3d next = GetPosition(at);
            least = new Vector3d(Math.Min(least.X, next.X), Math.Min(least.Y, next.Y), Math.Min(least.Z, next.Z));
            most = new Vector3d(Math.Max(most.X, next.X), Math.Max(most.Y, next.Y), Math.Max(most.Z, next.Z));
            covered += (next - previous).Length / Length;
            _steps[i] = at / covered;
            previous = next;
        }

        return AABB.NewPermanent(least.X - BoundsMargin, least.Y - BoundsMargin, least.Z - BoundsMargin,
            most.X + BoundsMargin, most.Y + BoundsMargin, most.Z + BoundsMargin);
    }

    private static (double Handle, double Radius) FindHandle(Vector3d from, Vector3d to, Vector3d fromAxis,
        Vector3d toAxis)
    {
        double angle = Math.Atan2(-toAxis.Z, -toAxis.X) - Math.Atan2(fromAxis.Z, fromAxis.X);
        angle = (angle + FullTurn) % FullTurn;
        angle = Math.Min(angle, FullTurn - angle);
        if (CurveMath.IsZero(angle))
            return (FindShiftHandle(from, to, fromAxis, toAxis), 0.0);
        if (CurveMath.Intersect(from, to, fromAxis.Cross(s_up), toAxis.Cross(s_up), DirectionAxis.Y) is not { } centre)
            return ((to - from).Length * DefaultHandleShare, 0.0);
        double radius = Math.Abs(centre.Second);
        double handle = radius * 4.0 / 3.0 * Math.Tan(angle / 4.0);
        return (CurveMath.IsZero(handle) ? 1.0 : handle, radius);
    }

    private static double FindShiftHandle(Vector3d from, Vector3d to, Vector3d fromAxis, Vector3d toAxis)
    {
        if (CurveMath.Intersect(from, to, fromAxis, toAxis.Cross(s_up), DirectionAxis.Y) is { } shift)
        {
            double least = Math.Min(Math.Abs(shift.First), Math.Abs(shift.Second));
            double most = Math.Max(Math.Abs(shift.First), Math.Abs(shift.Second));
            if (least > ShortestShift && most / least > 1.0 && most / least < WidestShift)
                return most - least;
        }

        return (to - from).Length * DefaultHandleShare;
    }
}
