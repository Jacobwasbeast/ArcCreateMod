using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Curves;

namespace ArcCreate.Trains.Graph;

internal sealed class TrackEdge
{
    private const double SharpestTurn = 7.0 / 8.0;
    private const double Quarter = 0.25;
    private const double FarthestStep = 5.0;
    private const double Margin = 0.5;

    internal TrackEdge(TrackNode from, TrackNode to, Curve curve)
    {
        From = from;
        To = to;
        Curve = curve;
        Data = new EdgeData(this);
        IsBetweenDimensions = from.Location.Dimension != to.Location.Dimension;
        Length = IsBetweenDimensions ? 0.0 : curve?.Shape.Length ?? (to.Position - from.Position).Length;
    }

    internal TrackNode From { get; }
    internal TrackNode To { get; }
    internal Curve Curve { get; }
    internal EdgeData Data { get; set; }
    internal bool IsBetweenDimensions { get; }
    internal double Length { get; }
    internal EdgeEnds Ends => new(From.Location, To.Location);
    internal TrackEdge Opposite => To.FindEdge(From);

    internal Vector3d LeavingDirection => (GetFlatPosition(Quarter) - GetFlatPosition(0.0)).Normalize();

    internal Vector3d ArrivingDirection => (GetFlatPosition(1.0) - GetFlatPosition(1.0 - Quarter)).Normalize();

    internal Vector3d GetDirectionAt(double distance)
    {
        double step = Margin / Length;
        double at = distance / Length;
        return (GetFlatPosition(Math.Min(1.0, at + step)) - GetFlatPosition(Math.Max(0.0, at - step))).Normalize();
    }

    internal bool CanLeadTo(TrackEdge other)
    {
        return IsBetweenDimensions || other.IsBetweenDimensions ||
               ArrivingDirection.Dot(other.LeavingDirection) > SharpestTurn;
    }

    internal double Advance(double at, double distance)
    {
        double share = distance / (Length == 0.0 ? 1.0 : Length);
        return Curve != null && Math.Abs(distance) <= FarthestStep ? Curve.Shape.Advance(at, share) : at + share;
    }

    internal Vector3d GetPosition(double at)
    {
        if (Curve != null)
            return Curve.Shape.GetPosition(Math.Clamp(at, 0.0, 1.0));
        return IsLifted && FindCurveAt(From) is { } first && FindCurveAt(To) is { } second
            ? CurveMath.Lerp(at, first.Shape.GetPosition(0.0), second.Shape.GetPosition(0.0))
            : GetFlatPosition(at);
    }

    internal Vector3d GetNormal(double at)
    {
        if (Curve != null)
            return Curve.Shape.GetPoint(Math.Clamp(at, 0.0, 1.0)).Up;
        return IsLifted && FindCurveAt(From) is { } first && FindCurveAt(To) is { } second
            ? CurveMath.Lerp(Margin, first.Shape.GetPoint(0.0).Up, second.Shape.GetPoint(0.0).Up)
            : From.Normal;
    }

    internal List<(double Here, double There)> FindCrossings(TrackEdge other)
    {
        var crossings = new List<(double, double)>();
        if (!CanCross(other))
            return crossings;
        double here = 0.0;
        foreach ((Vector3d start, Vector3d end) in GetPieces())
        {
            double there = 0.0;
            foreach ((Vector3d otherStart, Vector3d otherEnd) in other.GetPieces())
            {
                if (CurveMath.IntersectWithin(start, end, otherStart, otherEnd) is { } crossing)
                    crossings.Add((here + crossing.First, there + crossing.Second));
                there += Margin;
            }

            here += Margin;
        }

        return crossings;
    }

    private bool IsLifted => From.Location.Lift != 0 || To.Location.Lift != 0;

    private Vector3d GetFlatPosition(double at)
    {
        return Curve?.Shape.GetPosition(Math.Clamp(at, 0.0, 1.0)) ?? CurveMath.Lerp(at, From.Position, To.Position);
    }

    private bool CanCross(TrackEdge other)
    {
        if (IsBetweenDimensions || other.IsBetweenDimensions || Curve == null && other.Curve == null ||
            From.Location.Dimension != other.From.Location.Dimension)
            return false;
        double height = From.Position.Y;
        if (To.Position.Y != height || other.From.Position.Y != height || other.To.Position.Y != height)
            return false;
        return EdgeBounds.Of(this).Touches(EdgeBounds.Of(other));
    }

    private List<(Vector3d Start, Vector3d End)> GetPieces()
    {
        var pieces = new List<(Vector3d, Vector3d)>();
        if (Curve == null)
        {
            pieces.Add((From.Position, To.Position));
            return pieces;
        }

        Vector3d start = From.Position;
        for (int i = 1; i <= Curve.Shape.Segments; i++)
        {
            Vector3d end = GetFlatPosition(i * Margin / Length);
            pieces.Add((start, end));
            start = end;
        }

        return pieces;
    }

    private static Curve FindCurveAt(TrackNode node)
    {
        Curve found = null;
        foreach (TrackEdge edge in node.Edges)
            found = edge.Curve ?? found;
        return found;
    }
}
