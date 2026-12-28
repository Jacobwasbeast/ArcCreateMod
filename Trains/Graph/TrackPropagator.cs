using System;
using System.Collections.Generic;
using ArcCreate.Trains.Signals;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Trains.Graph;

internal static class TrackPropagator
{
    private const int MostSteps = 1000;
    private const int NodeSpacing = 16;

    internal static void Remove(Level level, BlockPos pos, List<TrackExit> exits)
    {
        Railway railway = Railway.Server;
        var beside = new HashSet<FarTrack>();
        foreach (TrackExit exit in exits)
        {
            RemoveNodes(railway, exit.Location, null);
            foreach (BlockPos adjacent in exit.Location.FindAdjacent())
                beside.Add(new FarTrack(adjacent, exit.Location.Dimension));
        }

        foreach (TrackGraph graph in new List<TrackGraph>(railway.Graphs))
            if (graph.IsEmpty)
                railway.Remove(graph);
        var changed = new HashSet<TrackGraph>();
        var removed = new FarTrack(pos, Railway.GetDimension(level));
        foreach (FarTrack other in beside)
            if (other != removed && Railway.FindLevel(level, other.Dimension) is { } itsLevel &&
                Add(itsLevel, other.Pos) is { } graph)
                changed.Add(graph);
        foreach (TrackGraph graph in changed)
            if (railway.FindGraph(graph.Id) == graph)
                railway.Separate(graph);
    }

    internal static void Change(Level level, BlockPos pos, Action change)
    {
        List<TrackExit> exits = TrackWalker.FindExits(level, pos, level.GetBlockState(pos), false);
        change();
        Remove(level, pos, exits);
        if (Add(level, pos) is { } graph)
            Railway.Server.Separate(graph);
    }

    internal static TrackGraph Add(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        if (!TrackBlock.Is(state))
            return null;
        TrackGraph graph = JoinGraphs(Railway.Server, RemoveReachable(level, pos, state));
        if (FindStart(level, pos, state) is not { } start)
            return graph;
        graph.AddNode(start.Location, start.Normal);
        foreach (TrackNode node in Build(level, graph, start))
            SignalPropagator.NoticeNode(graph, node);
        return graph;
    }

    private static HashSet<TrackGraph> RemoveReachable(Level level, BlockPos pos, BlockState state)
    {
        var graphs = new HashSet<TrackGraph>();
        Search(level, TrackWalker.FindExits(level, pos, state, false), (exit, isFirst, next) =>
            RemoveNodes(Railway.Server, exit.Location, graphs) ? SearchStep.Skip : SearchStep.Continue);
        return graphs;
    }

    private static TrackExit FindStart(Level level, BlockPos pos, BlockState state)
    {
        TrackExit start = null;
        Search(level, TrackWalker.FindExits(level, pos, state, true), (exit, isFirst, next) =>
        {
            if (!IsNode(exit, next, isFirst))
                return SearchStep.Continue;
            start = exit;
            return SearchStep.Stop;
        });
        return start;
    }

    private static HashSet<TrackNode> Build(Level level, TrackGraph graph, TrackExit start)
    {
        var added = new HashSet<TrackNode>();
        var frontier = new Queue<(TrackExit Parent, TrackExit Previous, TrackExit Current)>();
        frontier.Enqueue((start, null, start));
        for (int steps = 0; steps < MostSteps && frontier.TryDequeue(out var entry); steps++)
        {
            (TrackExit parent, TrackExit previous, TrackExit current) = entry;
            List<TrackExit> next = WalkOn(level, current, previous);
            if (previous != null && IsNode(current, next, false))
            {
                bool isNew = graph.AddNode(current.Location, current.Normal);
                TrackNode node = graph.FindNode(current.Location);
                graph.Connect(graph.FindNode(parent.Location), node, current.Curve);
                added.Add(node);
                parent = current;
                if (!isNew)
                    continue;
            }

            foreach (TrackExit exit in next)
                frontier.Enqueue((parent, current, exit));
        }

        return added;
    }

    private static void Search(Level level, List<TrackExit> starts,
        Func<TrackExit, bool, List<TrackExit>, SearchStep> visit)
    {
        var visited = new HashSet<TrackNodeLocation>();
        var frontier = new Queue<(TrackExit Previous, TrackExit Current)>();
        foreach (TrackExit start in starts)
            frontier.Enqueue((null, start));
        for (int steps = 0; steps < MostSteps && frontier.TryDequeue(out var entry); steps++)
        {
            (TrackExit previous, TrackExit current) = entry;
            List<TrackExit> next = WalkOn(level, current, previous);
            SearchStep step = visit(current, previous == null, next);
            if (step == SearchStep.Stop)
                return;
            if (step == SearchStep.Skip)
                continue;
            foreach (TrackExit exit in next)
                if (visited.Add(exit.Location))
                    frontier.Enqueue((current, exit));
        }
    }

    private static List<TrackExit> WalkOn(Level level, TrackExit current, TrackExit previous)
    {
        List<TrackExit> next = TrackWalker.Walk(level, current.Location, false);
        int back = previous == null ? -1 : next.FindIndex(exit => exit.Location == previous.Location);
        if (back >= 0)
            next.RemoveAt(back);
        return next;
    }

    private static bool RemoveNodes(Railway railway, TrackNodeLocation location, HashSet<TrackGraph> graphs)
    {
        bool isRemoved = false;
        foreach (TrackGraph graph in railway.Graphs)
        {
            if (graph.FindNode(location) is not { } node)
                continue;
            graph.RemoveNode(node);
            graphs?.Add(graph);
            isRemoved = true;
        }

        return isRemoved;
    }

    private static TrackGraph JoinGraphs(Railway railway, HashSet<TrackGraph> graphs)
    {
        TrackGraph kept = null;
        foreach (TrackGraph graph in graphs)
            if (!graph.IsEmpty)
                kept ??= graph;
        foreach (TrackGraph graph in graphs)
        {
            if (kept == null)
                kept = graph;
            else if (graph.IsEmpty && graph != kept)
                railway.Remove(graph);
            else if (graph != kept)
                railway.Merge(kept, graph);
        }

        return kept ?? railway.CreateGraph();
    }

    private static bool IsNode(TrackExit exit, List<TrackExit> next, bool isFirst)
    {
        if (next.Count - (isFirst ? 1 : 0) != 1 || exit.IsNode)
            return true;
        foreach (TrackExit other in next)
            if (other.IsNode || !other.IsInLineWith(exit))
                return true;
        TrackNodeLocation at = exit.Location;
        bool isAlongZ = at.X % 2 != 0 && at.Z % 2 == 0;
        return (isAlongZ ? at.Z : at.X) / 2 % NodeSpacing == 0;
    }

    private enum SearchStep
    {
        Continue,
        Skip,
        Stop
    }
}
