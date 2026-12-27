using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Graph;

namespace ArcCreate.Trains.Travel;

internal static class Steering
{
    private static readonly Vector3d s_up = new(0.0, 1.0, 0.0);

    internal static TrackEdge Choose(TravellingPoint point, List<TrackEdge> choices, SteerDirection direction)
    {
        double wanted = direction switch
        {
            SteerDirection.Left => -1.0,
            SteerDirection.Right => 1.0,
            _ => 0.0
        };
        Vector3d side = point.Edge.ArrivingDirection.Cross(s_up);
        TrackEdge best = choices[0];
        double closest = double.MaxValue;
        foreach (TrackEdge choice in choices)
        {
            double difference = Math.Abs(wanted - side.Dot(choice.LeavingDirection));
            if (difference > closest)
                continue;
            closest = difference;
            best = choice;
        }

        return best;
    }
}
