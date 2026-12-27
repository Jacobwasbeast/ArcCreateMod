using System.Collections.Generic;
using ArcCreate.Trains.Graph;

namespace ArcCreate.Trains.Travel;

internal class TravelGuide
{
    internal static TravelGuide Plain { get; } = new();

    internal virtual TrackEdge Choose(TravellingPoint point, List<TrackEdge> choices, bool isForward) => choices[0];

    internal virtual bool StopsAt(double distance, EdgePoint point, TrackNode from, TrackNode to) => false;

    internal virtual bool StopsAtPortal(EdgeEnds ends) => false;

    internal virtual void Cover(TrackEdge edge, double from, double to)
    {
    }

    internal virtual void EnterCurve(double distance, TrackEdge edge)
    {
    }
}
