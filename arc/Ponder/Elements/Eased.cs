using ArcCreate.Contraptions.Geometry;

namespace ArcCreate.Ponder.Elements;

internal struct Eased
{
    private Vector3d _last;

    internal Vector3d Value { get; private set; }

    internal readonly bool IsZero => _last == Vector3d.Zero && Value == Vector3d.Zero;

    internal void Remember() => _last = Value;

    internal void Move(Vector3d value) => Value = value;

    internal void Jump(Vector3d value)
    {
        Value = value;
        _last = value;
    }

    internal readonly Vector3d Get(float partialTicks) => _last + (Value - _last) * partialTicks;
}
