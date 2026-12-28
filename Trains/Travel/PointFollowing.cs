using System.Collections.Generic;
using ArcCreate.Trains.Graph;

namespace ArcCreate.Trains.Travel;

internal static class PointFollowing
{
    private const int LongestSearch = 20;

    internal static TrackEdge Choose(TravellingPoint leader, List<TrackEdge> choices, bool isForward)
    {
        return Find(leader, choices, isForward) ?? choices[0];
    }

    internal static TrackEdge Find(TravellingPoint leader, List<TrackEdge> choices, bool isForward)
    {
        if (leader.Edge == null)
            return null;
        TrackNode target = isForward ? leader.From : leader.To;
        foreach (TrackEdge choice in choices)
            if (choice.To == target || choice.To == (isForward ? leader.To : leader.From))
                return choice;
        return Search(target, choices);
    }

    private static TrackEdge Search(TrackNode target, List<TrackEdge> choices)
    {
        var frontiers = new Queue<TrackEdge>[choices.Count];
        var visited = new HashSet<TrackEdge>[choices.Count];
        for (int i = 0; i < choices.Count; i++)
        {
            frontiers[i] = new Queue<TrackEdge>();
            frontiers[i].Enqueue(choices[i]);
            visited[i] = new HashSet<TrackEdge> { choices[i] };
        }

        for (int step = 0; step < LongestSearch; step++)
            for (int i = 0; i < choices.Count; i++)
                if (frontiers[i].TryDequeue(out TrackEdge edge) && Reaches(target, edge, frontiers[i], visited[i]))
                    return choices[i];
        return null;
    }

    private static bool Reaches(TrackNode target, TrackEdge edge, Queue<TrackEdge> frontier,
        HashSet<TrackEdge> visited)
    {
        foreach (TrackEdge next in edge.To.Edges)
        {
            if (!visited.Add(next) || !edge.CanLeadTo(next))
                continue;
            if (next.To == target)
                return true;
            frontier.Enqueue(next);
        }

        return false;
    }
}
