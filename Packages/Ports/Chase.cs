using System;

namespace ArcCreate.Packages.Ports;

internal sealed class Chase
{
    private readonly float _step;
    private float _old;

    internal Chase(float step)
    {
        _step = step;
    }

    internal float Value { get; private set; }

    internal float Get(float partialTicks) => _old + (Value - _old) * partialTicks;

    internal void Reset() => Value = _old = 0.0f;

    internal void Tick(float target)
    {
        _old = Value;
        Value = Value < target ? Math.Min(target, Value + _step) : Math.Max(target, Value - _step);
    }
}
