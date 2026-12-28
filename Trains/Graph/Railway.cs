using System;
using System.Collections.Generic;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Signals;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Server;

namespace ArcCreate.Trains.Graph;

internal sealed class Railway
{
    private readonly Dictionary<long, TrackGraph> _graphs = new();
    private readonly Dictionary<long, SignalGroup> _groups = new();
    private readonly Random _random = new();
    private int _lastNodeId;

    internal Railway()
    {
        Trains = new RailwayTrains(this);
    }

    internal static Railway Client { get; set; } = new();
    internal static Railway Server { get; set; }

    internal RailwayTrains Trains { get; }
    internal RailwayFeed Feed { get; init; }
    internal Action Changed { get; init; }
    internal Dictionary<long, TrackGraph>.ValueCollection Graphs => _graphs.Values;
    internal Dictionary<long, SignalGroup>.ValueCollection Groups => _groups.Values;

    internal static Railway Of(Level level) => level.IsClientSide ? Client : Server;

    internal static int GetDimension(Level level) => level.Dimension.GetDimensionType().Id;

    internal static Level FindLevel(Level level, int dimension)
    {
        return level.IsClientSide || GetDimension(level) == dimension
            ? level
            : MinecraftServer.Instance.GetLevel(dimension);
    }

    internal static void Load(Level level, BlockPos pos)
    {
        if (!level.IsClientSide && !level.HasChunkAt(pos))
            level.ChunkSource.Create(pos.X >> 4, pos.Z >> 4);
    }

    internal long TakeId()
    {
        long id;
        do
            id = _random.NextInt64();
        while (id == 0L);
        return id;
    }

    internal int TakeNodeId() => ++_lastNodeId;

    internal void MarkChanged() => Changed?.Invoke();

    internal TrackGraph FindGraph(long id) => _graphs.GetValueOrDefault(id);

    internal SignalGroup FindGroup(long id) => _groups.GetValueOrDefault(id);

    internal TrackGraph FindGraph(TrackNodeLocation location)
    {
        foreach (TrackGraph graph in _graphs.Values)
            if (graph.FindNode(location) != null)
                return graph;
        return null;
    }

    internal TrackGraph FindGraphOf(EdgePoint point)
    {
        foreach (TrackGraph graph in _graphs.Values)
            if (graph.FindPoint(point.Id) == point)
                return graph;
        return null;
    }

    internal EdgePoint FindPoint(long id)
    {
        foreach (TrackGraph graph in _graphs.Values)
            if (graph.FindPoint(id) is { } point)
                return point;
        return null;
    }

    internal void Announce(EdgePoint point)
    {
        if (FindGraphOf(point) is { } graph)
            Feed?.AddPoint(graph, point);
        MarkChanged();
    }

    internal TrackGraph CreateGraph()
    {
        var graph = new TrackGraph(this, TakeId());
        AddOwnGroup(graph);
        Feed?.AddGraph(graph);
        Add(graph);
        return graph;
    }

    internal void Add(TrackGraph graph)
    {
        _graphs[graph.Id] = graph;
        MarkChanged();
    }

    internal void Add(SignalGroup group)
    {
        _groups[group.Id] = group;
        Feed?.ShowGroup(group);
    }

    internal void Remove(TrackGraph graph)
    {
        RemoveGroup(graph.Id);
        if (!_graphs.Remove(graph.Id))
            return;
        Feed?.RemoveGraph(graph);
        MarkChanged();
    }

    internal void RemoveGroup(long id)
    {
        if (_groups.Remove(id))
            Feed?.HideGroup(id);
    }

    internal void Merge(TrackGraph kept, TrackGraph other)
    {
        kept.Absorb(other);
        Trains.Follow(other, kept);
        Remove(other);
    }

    internal void Separate(TrackGraph graph)
    {
        List<List<TrackNode>> parts = graph.FindParts();
        for (int i = 1; i < parts.Count; i++)
        {
            TrackGraph part = graph.Split(parts[i][0], TakeId());
            AddOwnGroup(part);
            Add(part);
            Trains.FollowPart(graph, part);
        }
    }

    internal void Tick(MinecraftServer server)
    {
        foreach (SignalGroup group in _groups.Values)
            group.Clear();
        foreach (TrackGraph graph in _graphs.Values)
            graph.Tick(true);
        Trains.Tick();
        foreach (TrackGraph graph in _graphs.Values)
            graph.Tick(false);
        Feed.Send(server);
    }

    private void AddOwnGroup(TrackGraph graph) => Add(new SignalGroup(this, graph.Id, true));
}
