using System.Collections.Generic;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Travel;

namespace ArcCreate.Trains.Running;

internal sealed class PortalScout : TravelGuide
{
    private const int ExtraDistance = 10;
    private readonly TravellingPoint _end;
    private readonly int _dimension;
    private TrackNodeLocation? _found;

    private PortalScout(TravellingPoint end, int dimension)
    {
        _end = end;
        _dimension = dimension;
    }

    internal static TrackNodeLocation? Find(Carriage carriage, int dimension, bool isLeading)
    {
        var start = new TravellingPoint();
        start.MoveTo(isLeading ? carriage.LeadingPoint : carriage.TrailingPoint);
        var scout = new PortalScout(isLeading ? carriage.TrailingPoint : carriage.LeadingPoint, dimension);
        start.Travel((carriage.Spacing + ExtraDistance) * (isLeading ? -1.0 : 1.0), scout);
        return scout._found;
    }

    internal override TrackEdge Choose(TravellingPoint point, List<TrackEdge> choices, bool isForward)
    {
        return PointFollowing.Choose(_end, choices, isForward);
    }

    internal override bool StopsAtPortal(EdgeEnds ends)
    {
        if (ends.First.Dimension == _dimension)
            _found = ends.First;
        if (ends.Second.Dimension == _dimension)
            _found = ends.Second;
        return true;
    }
}
