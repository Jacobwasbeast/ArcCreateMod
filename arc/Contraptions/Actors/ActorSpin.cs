namespace ArcCreate.Contraptions.Actors;

internal sealed class ActorSpin
{
    private const float TicksPerSecond = 20.0f;
    private const float FullTurn = 360.0f;

    private float _angle;
    private float _step;

    internal static ActorSpin Of(ActorContext context)
    {
        if (context.Scratch is ActorSpin current)
            return current;
        var spin = new ActorSpin();
        context.Scratch = spin;
        return spin;
    }

    internal void Turn(float degreesPerSecond)
    {
        _step = degreesPerSecond / TicksPerSecond;
        _angle = (_angle + _step) % FullTurn;
    }

    internal float GetAngle(ActorContext context, float partialTicks)
    {
        return context.Behaviour.IsActive(context) ? _angle - _step * (1.0f - partialTicks) : _angle;
    }
}
