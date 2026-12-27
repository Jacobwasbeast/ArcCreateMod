using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Graph;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Travel;

internal sealed class TravellingPoint
{
    private const string PositionTag = "Position";

    internal TravellingPoint()
    {
    }

    internal TravellingPoint(TrackEdge edge, double position)
    {
        MoveTo(edge, position);
    }

    internal TrackEdge Edge { get; private set; }
    internal double Position { get; private set; }
    internal bool IsBlocked { get; private set; }
    internal TrackNode From => Edge?.From;
    internal TrackNode To => Edge?.To;
    internal Vector3d Place => GetPlace(0.0);

    internal void MoveTo(TrackEdge edge, double position)
    {
        Edge = edge;
        Position = position;
    }

    internal void MoveTo(TravellingPoint other) => MoveTo(other.Edge, other.Position);

    internal Vector3d GetPlace(double offset)
    {
        double share = Edge.Length == 0.0 ? 0.0 : (Position + offset) / Edge.Length;
        return Edge.GetPosition(share) + Edge.GetNormal(share);
    }

    internal double Travel(double distance, TravelGuide guide)
    {
        IsBlocked = false;
        if (Edge == null || distance == 0.0)
            return 0.0;
        bool isForward = distance > 0.0;
        double before = Position;
        double length = Edge.Length;
        Position = Edge.Advance(length == 0.0 ? 0.0 : before / length, distance) * length;
        double covered = isForward ? -before : before - length;
        if (Pass(guide, isForward, before, covered) is { } stop)
        {
            Position = stop;
            return Position - before;
        }

        return isForward ? RunForward(distance, covered, guide) : RunBack(distance, covered, guide);
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        if (Edge == null)
            return tag;
        Edge.Ends.Save(tag);
        tag.PutDouble(PositionTag, Position);
        return tag;
    }

    internal static TravellingPoint Load(CompoundTag tag, TrackGraph graph)
    {
        TrackEdge edge = graph == null || tag.IsEmpty() ? null : graph.FindEdge(EdgeEnds.Load(tag));
        return edge == null ? new TravellingPoint() : new TravellingPoint(edge, tag.GetDouble(PositionTag));
    }

    private double RunForward(double travelled, double covered, TravelGuide guide)
    {
        while (Position > Edge.Length)
        {
            double excess = Position - Edge.Length;
            TrackEdge next = FindNext(guide);
            if (next == null || next.IsBetweenDimensions && guide.StopsAtPortal(next.Ends))
            {
                Position = Edge.Length;
                IsBlocked = true;
                return travelled - excess;
            }

            covered += Edge.Length;
            Edge = next;
            Position = excess;
            if (Pass(guide, true, 0.0, covered) is not { } stop)
                continue;
            Position = stop;
            return travelled - excess + stop;
        }

        return travelled;
    }

    private double RunBack(double travelled, double covered, TravelGuide guide)
    {
        while (Position < 0.0)
        {
            double excess = Position;
            TrackEdge next = FindPrevious(guide);
            if (next == null || next.IsBetweenDimensions && guide.StopsAtPortal(next.Ends))
            {
                Position = 0.0;
                IsBlocked = true;
                return travelled - excess;
            }

            covered += Edge.Length;
            Edge = next;
            Position = excess + next.Length;
            double entered = Position;
            if (Pass(guide, false, next.Length, covered) is not { } stop)
                continue;
            Position = stop;
            return travelled - entered + stop;
        }

        return travelled;
    }

    private TrackEdge FindNext(TravelGuide guide)
    {
        TrackEdge only = null;
        List<TrackEdge> choices = null;
        foreach (TrackEdge edge in To.Edges)
            if (edge.To != From && Edge.CanLeadTo(edge))
                Collect(edge, ref only, ref choices);
        return choices == null ? only : guide.Choose(this, choices, true);
    }

    private TrackEdge FindPrevious(TravelGuide guide)
    {
        TrackEdge only = null;
        List<TrackEdge> choices = null;
        foreach (TrackEdge edge in From.Edges)
            if (edge.To != To && edge.Opposite is { } arrival && arrival.CanLeadTo(Edge))
                Collect(edge, ref only, ref choices);
        return (choices == null ? only : guide.Choose(this, choices, false))?.Opposite;
    }

    private static void Collect(TrackEdge edge, ref TrackEdge only, ref List<TrackEdge> choices)
    {
        if (only == null)
        {
            only = edge;
            return;
        }

        choices ??= new List<TrackEdge> { only };
        choices.Add(edge);
    }

    private double? Pass(TravelGuide guide, bool isForward, double before, double covered)
    {
        guide.Cover(Edge, before, Position);
        if (Edge.Curve != null)
            guide.EnterCurve(Math.Max(0.0, covered), Edge);
        IReadOnlyList<EdgePoint> points = Edge.Data.Points;
        for (int i = 0; i < points.Count; i++)
        {
            EdgePoint point = points[isForward ? i : points.Count - i - 1];
            double at = point.GetPositionOn(Edge);
            bool isPassed = isForward ? at >= before && at < Position : at > Position && at <= before;
            if (!isPassed)
                continue;
            double distance = covered + (isForward ? at : Edge.Length - at);
            if (guide.StopsAt(distance, point, isForward ? From : To, isForward ? To : From))
                return at;
        }

        return null;
    }
}
