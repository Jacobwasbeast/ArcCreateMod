using System;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Curves;

namespace ArcCreate.Trains.Graph;

internal sealed class TrackExit
{
    private const double InLine = 7.0 / 8.0;

    internal TrackExit(TrackNodeLocation location, Vector3d normal, Vector3d? direction, Curve curve, bool isNode)
    {
        Location = location;
        Normal = normal;
        Direction = direction?.Normalize();
        Curve = curve;
        IsNode = isNode;
    }

    internal TrackNodeLocation Location { get; }
    internal Vector3d Normal { get; }
    internal Vector3d? Direction { get; }
    internal Curve Curve { get; }
    internal bool IsNode { get; }

    internal bool IsInLineWith(TrackExit other)
    {
        return Direction is not { } first || other.Direction is not { } second || Math.Abs(first.Dot(second)) >= InLine;
    }
}
