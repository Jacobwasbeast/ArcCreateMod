using ArcCreate.Contraptions.Geometry;

namespace ArcCreate.Trains.Running;

internal struct SmoothAngle
{
    private float _previous;

    internal float Value { get; private set; }

    internal void Turn(float angle)
    {
        _previous = Value;
        Value = angle;
    }

    internal void Set(float angle)
    {
        _previous = angle;
        Value = angle;
    }

    internal readonly float Get(float partialTicks) => Angles.Between(_previous, Value, partialTicks);
}
