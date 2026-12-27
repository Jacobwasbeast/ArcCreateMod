namespace ArcCreate.Redstone.Links;

internal sealed class LinkGlow
{
    private const float Flashed = 2.0f;
    private const float Pace = 0.5f;

    private float _strength;
    private float _last;

    internal float Get(float partialTicks) => _last + (_strength - _last) * partialTicks;

    internal void Flash() => _strength = _last = Flashed;

    internal void Tick()
    {
        _last = _strength;
        _strength -= _strength * Pace;
    }
}
