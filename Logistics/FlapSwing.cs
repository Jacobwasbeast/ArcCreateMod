namespace ArcCreate.Logistics;

internal sealed class FlapSwing
{
    private const float Start = 0.25f;
    private const float Ease = 0.05f;

    private float _last = Start;
    private float _now = Start;

    internal float Get(float partialTicks) => _last + (_now - _last) * partialTicks;

    internal void Push(bool inward) => _last = _now = inward ? -1.0f : 1.0f;

    internal void Tick()
    {
        _last = _now;
        _now -= _now * Ease;
    }
}
