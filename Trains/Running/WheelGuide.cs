using System.Collections.Generic;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Travel;

namespace ArcCreate.Trains.Running;

internal sealed class WheelGuide : TravelGuide
{
    private readonly Carriage _carriage;
    private TravellingPoint _ahead;
    private TravellingPoint _behind;
    private Wheel _wheel;
    private bool _isForward;

    internal WheelGuide(Carriage carriage)
    {
        _carriage = carriage;
    }

    internal double Move(TravellingPoint point, double distance, TravellingPoint ahead, TravellingPoint behind,
        Wheel wheel)
    {
        _ahead = ahead;
        _behind = behind;
        _wheel = wheel;
        _isForward = distance > 0.0;
        return point.Travel(distance, this);
    }

    internal override TrackEdge Choose(TravellingPoint point, List<TrackEdge> choices, bool isForward)
    {
        TravellingPoint leader = isForward ? _ahead : _behind;
        return leader == null
            ? _carriage.Train.Navigation.Choose(point, choices)
            : PointFollowing.Choose(leader, choices, isForward);
    }

    internal override bool StopsAt(double distance, EdgePoint point, TrackNode from, TrackNode to)
    {
        if (_wheel == Wheel.Inner)
            return false;
        if (_wheel == Wheel.Front == _isForward)
            return _carriage.Train.Reach(point, to);
        _carriage.Train.Leave(point, from);
        return false;
    }

    internal override bool StopsAtPortal(EdgeEnds ends) => !_carriage.EnterPortal(ends);
}
