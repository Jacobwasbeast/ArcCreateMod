using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Graph;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Tracks;

internal sealed class TrackTilt
{
    private const string AngleTag = "Smoothing";
    private const double Opposite = -1.0 + 1.0 / 64.0;
    private const double SteepestRise = 1.0 - 1.0 / 512.0;
    private const int HighestLift = 15;
    private const double PixelsPerBlock = 16.0;
    private const double DegreesPerRadian = 180.0 / Math.PI;

    private readonly JointTrackBlockEntity _joint;
    private readonly List<CurveEnd> _handles = new();

    internal TrackTilt(JointTrackBlockEntity joint)
    {
        _joint = joint;
    }

    internal double? Angle { get; private set; }

    internal void Apply()
    {
        TrackShape shape = TrackBlock.ShapeOf(_joint.State);
        if (Angle != null || shape.IsJunction || shape.IsSlope || shape.IsPortal ||
            FindSlopes() is not { } slopes)
            return;
        TrackPropagator.Change(_joint.Level, _joint.Pos, () => Lean(shape, slopes.Low, slopes.High));
    }

    internal void Remember()
    {
        if (Angle == null)
            return;
        _handles.Clear();
        foreach (Curve curve in _joint.Curves)
            _handles.Add(curve.First);
    }

    internal void Undo()
    {
        if (Angle == null || _joint.Curves.Count == 2)
            return;
        TrackPropagator.Change(_joint.Level, _joint.Pos, Flatten);
        _joint.Publish();
    }

    internal int GetLift(Vector3d end)
    {
        if (Angle == null)
            return 0;
        foreach (Curve curve in _joint.Curves)
            if (TrackNodeLocation.IsAbove(curve.First.Start, end))
                return curve.First.Lift;
        foreach (CurveEnd handle in _handles)
            if (TrackNodeLocation.IsAbove(handle.Start, end))
                return handle.Lift;
        return 0;
    }

    internal void Copy(TrackTilt other) => Angle = other.Angle;

    internal void Save(CompoundTag tag)
    {
        if (Angle is { } angle)
            tag.PutDouble(AngleTag, angle);
    }

    internal void Load(CompoundTag tag)
    {
        Angle = tag.Contains(AngleTag) ? tag.GetDouble(AngleTag) : null;
    }

    private void Lean(TrackShape shape, Curve low, Curve high)
    {
        _joint.TakeAll();
        double length = shape.Axes[0].Length;
        double rise = (high.Second.Start.Y - low.Second.Start.Y) / (low.Shape.Length + high.Shape.Length);
        Vector3d across = high.First.Start - low.First.Start;
        bool isFlipped = across.X + 2.0 * across.Z <= 0.0;
        Angle = Math.Atan(rise) * DegreesPerRadian * (isFlipped ? -1.0 : 1.0);
        int lift = Math.Clamp((int)(rise * length * PixelsPerBlock), 0, HighestLift);
        Vector3d raised = (across.Normalize() + new Vector3d(0.0, Math.Clamp(rise, 0.0, SteepestRise), 0.0))
            .Normalize() * length;
        Connect(low.WithFirst(low.First with { Axis = Lean(low, -rise), Lift = 0 }));
        Connect(high.WithFirst(high.First with
        {
            Start = low.First.Start + raised, Axis = Lean(high, rise), Lift = lift
        }));
    }

    private void Flatten()
    {
        List<Curve> curves = _joint.TakeAll();
        Angle = null;
        foreach (Curve curve in curves)
            Connect(Flatten(curve));
        _handles.Clear();
    }

    private static Vector3d Lean(Curve curve, double rise)
    {
        return (curve.First.Axis + new Vector3d(0.0, rise, 0.0)).Normalize();
    }

    private static Curve Flatten(Curve curve)
    {
        CurveEnd first = curve.First;
        return curve.WithFirst(first with
        {
            Start = TrackNodeLocation.Snap(first.Start),
            Axis = new Vector3d(first.Axis.X, 0.0, first.Axis.Z).Normalize(), Lift = 0
        });
    }

    private (Curve Low, Curve High)? FindSlopes()
    {
        Curve first = null;
        Curve second = null;
        foreach (Curve curve in _joint.Curves)
        {
            if (!curve.IsSloped)
                continue;
            if (first == null)
            {
                first = curve;
                continue;
            }

            if (second != null || curve.First.Axis.Normalize().Dot(first.First.Axis.Normalize()) > Opposite)
                return null;
            second = curve;
        }

        if (second == null)
            return null;
        if (first.Second.Start.Y > second.Second.Start.Y)
            (first, second) = (second, first);
        return first.Second.Start.Y > first.First.Start.Y || second.Second.Start.Y < second.First.Start.Y
            ? null
            : (first, second);
    }

    private void Connect(Curve curve)
    {
        if (JointTrackBlockEntity.Make(_joint.Level, curve.Target) is not { } other)
            return;
        _joint.Add(curve);
        other.Add(curve.Reverse());
    }
}
