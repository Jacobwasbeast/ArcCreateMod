using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Travel;

namespace ArcCreate.Trains.Carriages;

internal sealed class WheelApproach
{
    private readonly TravellingPoint _wheel;
    private readonly TravellingPoint _target = new();
    private readonly ApproachGuide _guide;
    private double _distance;

    internal WheelApproach(TravellingPoint wheel)
    {
        _wheel = wheel;
        _guide = new ApproachGuide(_target);
    }

    internal void Aim(TrackEdge edge, double position, bool isFirst)
    {
        _target.MoveTo(edge, position);
        double? distance = isFirst ? null : WheelDistance.Find(_wheel, _target);
        _distance = distance ?? 0.0;
        if (distance == null)
            _wheel.MoveTo(_target);
    }

    internal void Step(double share)
    {
        if (_distance == 0.0)
            return;
        _guide.IsLost = false;
        _wheel.Travel(_distance * share, _guide);
        if (!_guide.IsLost)
            return;
        _wheel.MoveTo(_target);
        _distance = 0.0;
    }
}
