using System;
using System.Collections.Generic;
using ArcCreate.Trains.Graph;

namespace ArcCreate.Trains.Signals;

internal static class SignalPropagator
{
    internal static void Release(TrackGraph graph, SignalBoundary signal, bool isFirst)
    {
        Walk(graph, signal, isFirst, RequestUpdate, edge => edge.Data.SetGroup(graph, 0L));
    }

    internal static void NoticeNode(TrackGraph graph, TrackNode node)
    {
        Walk(graph, node, null, RequestUpdate, edge => edge.Data.SetGroup(graph, 0L), false);
    }

    internal static void Spread(TrackGraph graph, SignalBoundary signal, bool isFirst)
    {
        Railway railway = graph.Railway;
        var group = new SignalGroup(railway, railway.TakeId(), false);
        railway.Add(group);
        signal.SetGroup(railway, isFirst, group.Id);
        railway.Feed.AddPoint(graph, signal);
        Walk(graph, signal, isFirst, (side, next) =>
        {
            railway.RemoveGroup(next.GetGroup(side));
            next.Join(railway, side, group.Id);
            railway.Feed.AddPoint(graph, next);
            return true;
        }, edge =>
        {
            if (edge.Data.OwnGroup != 0L)
                railway.RemoveGroup(edge.Data.OwnGroup);
            edge.Data.SetGroup(graph, group.Id);
        });
        group.ChooseColor();
        railway.Feed.ShowGroup(group);
        railway.MarkChanged();
    }

    internal static List<SignalFacing> FindFollowing(TrackGraph graph, SignalBoundary signal, bool isFirst)
    {
        var following = new List<SignalFacing>();
        Walk(graph, signal, isFirst, (side, next) =>
        {
            var facing = new SignalFacing(next.Id, !next.IsPrimary(side));
            if (!following.Contains(facing))
                following.Add(facing);
            return false;
        }, null);
        return following;
    }

    private static bool RequestUpdate(TrackNode side, SignalBoundary signal)
    {
        signal.RequestUpdate(side);
        return false;
    }

    private static void Walk(TrackGraph graph, SignalBoundary signal, bool isFirst,
        Func<TrackNode, SignalBoundary, bool> meet, Action<TrackEdge> cross)
    {
        TrackEdge edge = graph.FindEdge(isFirst ? signal.Ends : signal.Ends.Reverse());
        if (edge == null)
            return;
        if (cross != null)
        {
            edge.Data.RefreshCrossings(graph);
            Publish(graph, edge);
        }

        if (edge.Data.FindNext(EdgePointKind.Signal, signal.GetPositionOn(edge)) is SignalBoundary near)
        {
            if (!meet(edge.From, near))
                return;
            edge.Data.RefreshCrossings(graph);
            graph.Railway.Trains.NoticeSignals(graph, edge);
            return;
        }

        Walk(graph, edge.To, edge, meet, cross, cross == null);
    }

    private static void Walk(TrackGraph graph, TrackNode start, TrackEdge arrival,
        Func<TrackNode, SignalBoundary, bool> meet, Action<TrackEdge> cross, bool isTravelling)
    {
        var visited = new HashSet<TrackEdge>();
        var frontier = new Queue<(TrackNode Node, TrackEdge Arrival)>();
        frontier.Enqueue((start, arrival));
        while (frontier.TryDequeue(out (TrackNode Node, TrackEdge Arrival) entry))
            foreach (TrackEdge edge in entry.Node.Edges)
            {
                if (edge.To == entry.Arrival?.From || !visited.Add(edge) ||
                    isTravelling && !entry.Arrival.CanLeadTo(edge))
                    continue;
                visited.Add(edge.Opposite);
                if (MeetSignal(graph, edge, meet))
                    continue;
                CrossEdge(graph, edge, cross);
                frontier.Enqueue((edge.To, edge));
            }
    }

    private static bool MeetSignal(TrackGraph graph, TrackEdge edge, Func<TrackNode, SignalBoundary, bool> meet)
    {
        if (edge.Data.FindNext(EdgePointKind.Signal, 0.0) is not SignalBoundary signal)
            return false;
        if (!meet(edge.From, signal))
            return true;
        edge.Data.RefreshCrossings(graph);
        Publish(graph, edge);
        return true;
    }

    private static void CrossEdge(TrackGraph graph, TrackEdge edge, Action<TrackEdge> cross)
    {
        if (cross == null)
            return;
        cross(edge);
        cross(edge.Opposite);
        Publish(graph, edge);
    }

    private static void Publish(TrackGraph graph, TrackEdge edge)
    {
        graph.Railway.Feed.ChangeEdge(graph, edge);
        graph.Railway.Feed.ChangeEdge(graph, edge.Opposite);
        graph.Railway.Trains.NoticeSignals(graph, edge);
    }
}
