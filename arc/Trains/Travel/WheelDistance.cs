using System.Collections.Generic;
using ArcCreate.Trains.Graph;

namespace ArcCreate.Trains.Travel;

internal static class WheelDistance
{
    private const double Farthest = 32.0;

    internal static double? Find(TravellingPoint from, TravellingPoint to)
    {
        if (from.Edge == null || to.Edge == null)
            return null;
        if (from.Edge == to.Edge)
            return to.Position - from.Position;
        double? ahead = Search(from.Edge, from.Edge.Length - from.Position, to.Edge, to.Position);
        if (from.Edge.Opposite is not { } start || to.Edge.Opposite is not { } end)
            return ahead;
        double? behind = Search(start, from.Position, end, to.Edge.Length - to.Position);
        if (behind is not { } back)
            return ahead;
        return ahead is { } forward && forward <= back ? forward : -back;
    }

    private static double? Search(TrackEdge start, double toEnd, TrackEdge target, double targetPosition)
    {
        var seen = new HashSet<TrackEdge> { start };
        var frontier = new PriorityQueue<TrackEdge, double>();
        frontier.Enqueue(start, toEnd);
        while (frontier.TryDequeue(out TrackEdge edge, out double distance))
        {
            if (edge == target)
                return distance - edge.Length + targetPosition;
            if (distance > Farthest)
                continue;
            foreach (TrackEdge next in edge.To.Edges)
                if (edge.CanLeadTo(next) && seen.Add(next))
                    frontier.Enqueue(next, distance + next.Length);
        }
        return null;
    }
}
