using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Elevators;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Sounds;

namespace ArcCreate.Contraptions.GameActors;

internal sealed class BellActor : ActorBehaviour
{
    private const float Volume = 2.0f;
    private const float SoundRange = 16.0f;

    public override void Tick(ActorContext context)
    {
        if (context.Contraption is not ElevatorContraption elevator)
            return;
        bool hasLeft = context.Scratch != null;
        if (elevator.HasArrived == !hasLeft)
            return;
        context.Scratch = hasLeft ? null : context;
        if (hasLeft)
            Ring(context);
    }

    public override void OnMotionChanged(ActorContext context, Vector3d before)
    {
        if (context.Contraption is ElevatorContraption)
            return;
        if (context.IsFirstMovement ||
            before.Dot(context.Motion) <= 0.0 && context.LocalMotion != Vector3d.Zero)
            Ring(context);
    }

    public override void Stop(ActorContext context)
    {
        if (IsActive(context))
            Ring(context);
    }

    private static void Ring(ActorContext context)
    {
        if (context.Level.IsClientSide || context.Position is not { } position)
            return;
        context.Level.PlaySound(null, position.ToBlockPos(), SoundEvents.BellBlock, SoundSource.Blocks, Volume, 1.0f,
            SoundRange);
    }
}
