using System;

namespace ArcCreate.Contraptions.Actors;

internal sealed class ActorSpin
{
    private const float TicksPerSecond = 20.0f;
    private const float FullTurn = 360.0f;
    private const double RollBoost = 1.25;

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

    internal void Turn(float degreesPerSecond) => Advance(degreesPerSecond / TicksPerSecond);

    internal void Roll(ActorContext context, double radius)
    {
        double turned = context.Contraption.IsStalled ? 0.0 : context.Motion.Length / radius;
        Advance((float)(turned * RollBoost * FullTurn / Math.Tau));
    }

    private void Advance(float degrees)
    {
        _step = degrees;
        _angle = (_angle + _step) % FullTurn;
    }

    internal float GetAngle(ActorContext context, float partialTicks)
    {
        return context.Behaviour.IsActive(context) ? _angle - _step * (1.0f - partialTicks) : _angle;
    }
}
