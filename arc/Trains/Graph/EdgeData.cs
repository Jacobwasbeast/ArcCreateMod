using System;
using System.Collections.Generic;
using ArcCreate.Trains.Signals;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Graph;

internal sealed class EdgeData
{
    private const string GroupTag = "Group";
    private const string PointsTag = "Points";
    private const string CrossingsTag = "Crossings";
    private const double Nearness = 1.0E-5;
    private const double SearchMargin = 0.5;

    private readonly TrackEdge _edge;
    private readonly List<EdgePoint> _points = new();
    private readonly List<EdgeCrossing> _crossings = new();
    private long _group;

    internal EdgeData(TrackEdge edge)
    {
        _edge = edge;
    }

    internal IReadOnlyList<EdgePoint> Points => _points;
    internal IReadOnlyList<EdgeCrossing> Crossings => _crossings;
    internal bool HasSignals => FindNext(EdgePointKind.Signal, 0.0) != null;
    internal long OwnGroup => _group;

    internal long GetGroup(TrackGraph graph) => _group == 0L ? graph.Id : _group;

    internal void SetGroup(TrackGraph graph, long group)
    {
        if (group != _group)
            RefreshCrossings(graph);
        _group = group;
    }

    internal void Restore(long group, IEnumerable<EdgePoint> points)
    {
        _group = group;
        _points.Clear();
        _points.AddRange(points);
    }

    internal long GetGroupAt(TrackGraph graph, double position)
    {
        if (FindNext(EdgePointKind.Signal, 0.0) is not SignalBoundary first)
            return GetGroup(graph);
        long group = first.GetGroup(_edge.From);
        foreach (EdgePoint point in _points)
        {
            if (point is not SignalBoundary signal)
                continue;
            if (signal.GetPositionOn(_edge) >= position)
                return group;
            group = signal.GetGroup(_edge.To);
        }

        return group;
    }

    internal void RefreshCrossings(TrackGraph graph)
    {
        foreach (EdgeCrossing crossing in _crossings)
            if (crossing.Group != 0L)
                graph.Railway.FindGroup(crossing.Group)?.RemoveCrossing(crossing.Id);
        if (_crossings.Count > 0)
            graph.DeferCrossings(_edge);
    }

    internal void AddCrossing(TrackGraph graph, EdgeCrossing crossing)
    {
        foreach (EdgeCrossing known in _crossings)
            if (known.Matches(crossing.Position, crossing.Target))
                return;
        _crossings.Add(crossing);
        graph.DeferCrossings(_edge);
    }

    internal void RemoveCrossing(TrackGraph graph, long id)
    {
        RefreshCrossings(graph);
        _crossings.RemoveAll(crossing => crossing.Id == id);
    }

    internal void AddPoint(TrackGraph graph, EdgePoint point)
    {
        if (point.Kind == EdgePointKind.Signal && !HasSignals)
        {
            RefreshCrossings(graph);
            _group = 0L;
        }

        double position = point.GetPositionOn(_edge);
        int index = _points.FindIndex(other => other.GetPositionOn(_edge) > position);
        _points.Insert(index < 0 ? _points.Count : index, point);
    }

    internal void RemovePoint(TrackGraph graph, EdgePoint point)
    {
        if (!_points.Remove(point) || point.Kind != EdgePointKind.Signal || HasSignals)
            return;
        RefreshCrossings(graph);
        _group = 0L;
    }

    internal EdgePoint FindNext(EdgePointKind kind, double after)
    {
        foreach (EdgePoint point in _points)
            if (point.Kind == kind && point.GetPositionOn(_edge) > after)
                return point;
        return null;
    }

    internal EdgePoint FindAt(EdgePointKind kind, double position)
    {
        EdgePoint next = FindNext(kind, position - SearchMargin);
        return next != null && Math.Abs(next.GetPositionOn(_edge) - position) < Nearness ? next : null;
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutLong(GroupTag, _group);
        var points = new ListTag();
        foreach (EdgePoint point in _points)
            points.Add(new LongTag(point.Id));
        tag.Put(PointsTag, points);
        var crossings = new ListTag();
        foreach (EdgeCrossing crossing in _crossings)
            crossings.Add(crossing.Save());
        tag.Put(CrossingsTag, crossings);
        return tag;
    }

    internal void Load(CompoundTag tag, TrackGraph graph)
    {
        _group = tag.GetLong(GroupTag);
        ListTag points = tag.GetList(PointsTag, Tag.TagLong);
        for (int i = 0; i < points.Size(); i++)
            if (graph.FindPoint(((LongTag)points.Get(i)).GetAsLong()) is { } point)
                _points.Add(point);
        ListTag crossings = tag.GetList(CrossingsTag, Tag.TagCompound);
        for (int i = 0; i < crossings.Size(); i++)
            _crossings.Add(EdgeCrossing.Load(crossings.GetCompound(i)));
    }
}
