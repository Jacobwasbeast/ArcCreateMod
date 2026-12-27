using ConsolesForever.Util.Math;

namespace ArcCreate.Decoration.Clocks;

internal sealed class ClockHand
{
    private const float Ease = 0.2f;
    private float _angle;
    private float _lastAngle;

    internal void Chase(float target)
    {
        _lastAngle = _angle;
        _angle += Mth.WrapDegrees(target - _angle) * Ease;
    }

    internal float GetAngle(float partialTicks) => _lastAngle + (_angle - _lastAngle) * partialTicks;
}
