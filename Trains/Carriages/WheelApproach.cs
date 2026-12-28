using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Travel;

namespace ArcCreate.Trains.Carriages;

internal sealed class WheelApproach
{
    private readonly TravellingPoint _wheel;
    private readonly TravellingPoint _target = new();
    private readonly TravellingPoint _before = new();
    private readonly ApproachGuide _guide;
    private double _distance;
    private double _pace;

    internal WheelApproach(TravellingPoint wheel)
    {
        _wheel = wheel;
        _guide = new ApproachGuide(_target);
    }

    internal void Aim(TrackEdge edge, double position, bool isFirst)
    {
        _before.MoveTo(_target);
        _target.MoveTo(edge, position);
        _pace = isFirst ? 0.0 : WheelDistance.Find(_before, _target) ?? 0.0;
        double? distance = isFirst ? null : WheelDistance.Find(_wheel, _target);
        _distance = distance ?? 0.0;
        if (distance == null)
            _wheel.MoveTo(_target);
    }

    internal void Step(double share, bool hasArrived)
    {
        double distance = hasArrived ? _pace : _distance;
        if (distance == 0.0)
            return;
        _guide.IsLost = false;
        _wheel.Travel(distance * share, _guide);
        if (!_guide.IsLost)
            return;
        _wheel.MoveTo(_target);
        _distance = 0.0;
        _pace = 0.0;
    }
}
