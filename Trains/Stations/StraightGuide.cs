using System.Collections.Generic;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Travel;

namespace ArcCreate.Trains.Stations;

internal sealed class StraightGuide : TravelGuide
{
    internal static StraightGuide Instance { get; } = new();

    internal override TrackEdge Choose(TravellingPoint point, List<TrackEdge> choices, bool isForward)
    {
        foreach (TrackEdge choice in choices)
            if (choice.Curve == null)
                return choice;
        return choices[0];
    }
}
