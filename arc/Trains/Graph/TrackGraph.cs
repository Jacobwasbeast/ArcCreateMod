using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Signals;

namespace ArcCreate.Trains.Graph;

internal sealed class TrackGraph
{
    private readonly Dictionary<TrackNodeLocation, TrackNode> _nodes = new();
    private readonly Dictionary<int, TrackNode> _nodesById = new();
    private readonly Dictionary<long, EdgePoint> _points = new();
    private readonly List<TrackEdge> _deferred = new();

    internal TrackGraph(Railway railway, long id)
    {
        Railway = railway;
        Id = id;
    }

    internal Railway Railway { get; }
    internal long Id { get; }
    internal bool IsEmpty => _nodes.Count == 0;
    internal Dictionary<TrackNodeLocation, TrackNode>.ValueCollection Nodes => _nodes.Values;
    internal Dictionary<long, EdgePoint>.ValueCollection Points => _points.Values;

    internal TrackNode FindNode(TrackNodeLocation location) => _nodes.GetValueOrDefault(location);

    internal TrackNode FindNode(int id) => _nodesById.GetValueOrDefault(id);

    internal TrackEdge FindEdge(EdgeEnds ends) => FindNode(ends.First)?.FindEdge(FindNode(ends.Second));

    internal EdgePoint FindPoint(long id) => _points.GetValueOrDefault(id);

    internal bool AddNode(TrackNodeLocation location, Vector3d normal)
    {
        if (_nodes.ContainsKey(location))
            return false;
        AddNode(new TrackNode(Railway.TakeNodeId(), location, normal));
        return true;
    }

    internal void AddNode(TrackNode node)
    {
        if (FindNode(node.Location) is { } replaced)
            RemoveNode(replaced);
        _nodes.Add(node.Location, node);
        _nodesById[node.Id] = node;
        Railway.Feed?.AddNode(this, node);
        Railway.MarkChanged();
    }

    internal void RestoreNode(TrackNode node)
    {
        _nodes[node.Location] = node;
        _nodesById[node.Id] = node;
    }

    internal void RemoveNode(TrackNode node)
    {
        if (!_nodes.Remove(node.Location))
            return;
        _nodesById.Remove(node.Id);
        Railway.Trains.LoseNode(this, node);
        Railway.Feed?.RemoveNode(this, node);
        Railway.MarkChanged();
        foreach (TrackEdge edge in new List<TrackEdge>(node.Edges))
        {
            RemoveEdge(edge);
            edge.To.Remove(node);
        }
    }

    internal void Connect(TrackNode from, TrackNode to, Curve curve)
    {
        var ahead = new TrackEdge(from, to, curve);
        var back = new TrackEdge(to, from, curve?.Reverse());
        if (Railway.Feed != null)
            FindCrossings(ahead, back);
        from.Put(ahead);
        to.Put(back);
        Railway.Feed?.AddEdge(this, ahead);
        Railway.MarkChanged();
    }

    internal void AddPoint(EdgePoint point)
    {
        _points[point.Id] = point;
        TrackEdge edge = FindEdge(point.Ends);
        Railway.Feed?.AddPoint(this, point);
        AttachPoint(edge, point);
        AttachPoint(edge?.Opposite, point);
        Railway.MarkChanged();
    }

    internal void RestorePoint(EdgePoint point) => _points[point.Id] = point;

    internal void RemovePoint(EdgePoint point)
    {
        if (!_points.Remove(point.Id))
            return;
        point.Leave(this);
        TrackEdge edge = FindEdge(point.Ends);
        DetachPoint(edge, point);
        DetachPoint(edge?.Opposite, point);
        Railway.Feed?.RemovePoint(this, point);
        Railway.MarkChanged();
    }

    internal void ForgetPoint(long id) => _points.Remove(id);

    internal void Absorb(TrackGraph other)
    {
        Railway.Feed?.Merge(this, other);
        foreach (TrackNode node in other._nodes.Values)
        {
            if (!_nodes.TryAdd(node.Location, node))
                continue;
            _nodesById[node.Id] = node;
        }

        foreach (TrackNode node in other._nodes.Values)
            if (_nodes[node.Location] is { } kept && kept != node)
                foreach (TrackEdge edge in node.Edges)
                    MoveEdge(edge, kept, _nodes[edge.To.Location]);
        foreach ((long id, EdgePoint point) in other._points)
            _points[id] = point;
        other._nodes.Clear();
        other._nodesById.Clear();
        other._points.Clear();
        Railway.MarkChanged();
    }

    internal List<List<TrackNode>> FindParts()
    {
        var parts = new List<List<TrackNode>>();
        var known = new HashSet<TrackNode>();
        foreach (TrackNode node in _nodes.Values)
            if (!known.Contains(node))
                parts.Add(FindPart(node, known));
        return parts;
    }

    internal TrackGraph Split(TrackNode seed, long id)
    {
        Railway.Feed?.Split(this, seed, id);
        var part = new TrackGraph(Railway, id);
        foreach (TrackNode node in FindPart(seed, new HashSet<TrackNode>()))
        {
            _nodes.Remove(node.Location);
            _nodesById.Remove(node.Id);
            part._nodes[node.Location] = node;
            part._nodesById[node.Id] = node;
            foreach (TrackEdge edge in node.Edges)
                foreach (EdgePoint point in edge.Data.Points)
                {
                    _points.Remove(point.Id);
                    part._points[point.Id] = point;
                }
        }

        Railway.MarkChanged();
        return part;
    }

    internal void DeferCrossings(TrackEdge edge) => _deferred.Add(edge);

    internal void Tick(bool isBeforeTrains)
    {
        foreach (EdgePoint point in _points.Values)
            point.Tick(this, isBeforeTrains);
        if (isBeforeTrains)
            JoinCrossingGroups();
    }

    private static List<TrackNode> FindPart(TrackNode seed, HashSet<TrackNode> known)
    {
        var part = new List<TrackNode> { seed };
        known.Add(seed);
        for (int i = 0; i < part.Count; i++)
            foreach (TrackEdge edge in part[i].Edges)
                if (known.Add(edge.To))
                    part.Add(edge.To);
        return part;
    }

    private static void MoveEdge(TrackEdge edge, TrackNode from, TrackNode to)
    {
        var moved = new TrackEdge(from, to, edge.Curve);
        moved.Data.Restore(edge.Data.OwnGroup, edge.Data.Points);
        from.Put(moved);
    }

    private void RemoveEdge(TrackEdge edge)
    {
        foreach (EdgePoint point in new List<EdgePoint>(edge.Data.Points))
        {
            if (Railway.Feed != null)
                point.Invalidate(Railway);
            _points.Remove(point.Id);
        }

        foreach (EdgeCrossing crossing in edge.Data.Crossings)
        {
            if (Railway.FindGraph(crossing.Target.First) is not { } graph)
                continue;
            TrackEdge crossed = graph.FindEdge(crossing.Target);
            crossed?.Data.RemoveCrossing(graph, crossing.Id);
            crossed?.Opposite?.Data.RemoveCrossing(graph, crossing.Id);
        }
    }

    private void AttachPoint(TrackEdge edge, EdgePoint point)
    {
        if (edge == null)
            return;
        edge.Data.AddPoint(this, point);
        Railway.Feed?.ChangeEdge(this, edge);
    }

    private void DetachPoint(TrackEdge edge, EdgePoint point)
    {
        if (edge == null)
            return;
        edge.Data.RemovePoint(this, point);
        Railway.Feed?.ChangeEdge(this, edge);
    }

    private void FindCrossings(TrackEdge ahead, TrackEdge back)
    {
        foreach (TrackGraph graph in Railway.Graphs)
            foreach (TrackNode node in graph.Nodes)
                foreach (TrackEdge other in node.Edges)
                    if (other.Curve is not { IsPrimary: true } && !SharesNode(ahead, other))
                        AddCrossings(ahead, back, graph, other);
    }

    private static bool SharesNode(TrackEdge edge, TrackEdge other)
    {
        return other.From == edge.From || other.From == edge.To || other.To == edge.From || other.To == edge.To;
    }

    private void AddCrossings(TrackEdge ahead, TrackEdge back, TrackGraph graph, TrackEdge other)
    {
        foreach ((double here, double there) in ahead.FindCrossings(other))
        {
            long id = Railway.TakeId();
            ahead.Data.AddCrossing(this, new EdgeCrossing(id, here, other.Ends, there));
            back.Data.AddCrossing(this, new EdgeCrossing(id, ahead.Length - here, other.Ends, there));
            other.Data.AddCrossing(graph, new EdgeCrossing(id, there, ahead.Ends, here));
            other.Opposite?.Data.AddCrossing(graph, new EdgeCrossing(id, other.Length - there, ahead.Ends, here));
        }
    }

    private void JoinCrossingGroups()
    {
        if (_deferred.Count == 0)
            return;
        foreach (TrackEdge edge in _deferred)
            if (FindEdge(edge.Ends) == edge)
                foreach (EdgeCrossing crossing in edge.Data.Crossings)
                    JoinGroups(edge, crossing);
        _deferred.Clear();
    }

    private void JoinGroups(TrackEdge edge, EdgeCrossing crossing)
    {
        if (Railway.FindGraph(crossing.Target.First) is not { } graph ||
            graph.FindEdge(crossing.Target) is not { } crossed)
            return;
        long group = edge.Data.GetGroupAt(this, crossing.Position);
        long other = crossed.Data.GetGroupAt(graph, crossing.TargetPosition);
        SignalGroup first = Railway.FindGroup(group);
        SignalGroup second = Railway.FindGroup(other);
        if (first == null || second == null)
            return;
        crossing.Group = group;
        first.AddCrossing(crossing.Id, other);
        second.AddCrossing(crossing.Id, group);
    }
}
