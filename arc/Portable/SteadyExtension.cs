using System;

namespace ArcCreate.Portable;

internal sealed class SteadyExtension
{
    private const float Step = 0.25f;

    private float _last;
    private float _now;
    private float _target;

    internal bool IsSettled => _last == _now && _now == _target;

    internal float Get(float partialTicks) => _last + (_now - _last) * partialTicks;

    internal void Aim(float target) => _target = target;

    internal void Tick()
    {
        _last = _now;
        _now += Math.Clamp(_target - _now, -Step, Step);
    }
}
