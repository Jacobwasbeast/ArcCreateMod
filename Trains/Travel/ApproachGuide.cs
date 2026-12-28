using System.Collections.Generic;
using ArcCreate.Trains.Graph;

namespace ArcCreate.Trains.Travel;

internal sealed class ApproachGuide : TravelGuide
{
    private readonly TravellingPoint _target;

    internal ApproachGuide(TravellingPoint target)
    {
        _target = target;
    }

    internal bool IsLost { get; set; }

    internal override TrackEdge Choose(TravellingPoint point, List<TrackEdge> choices, bool isForward)
    {
        TrackEdge found = PointFollowing.Find(_target, choices, isForward);
        IsLost |= found == null;
        return found ?? choices[0];
    }
}
