using ArcCreate.Contraptions.Actors;

namespace ArcCreate.Fluids.Tanks;

internal sealed class TankActor : ActorBehaviour
{
    public override bool TicksWhileDisabled => true;

    public override void Tick(ActorContext context)
    {
        if (context.Level.IsClientSide)
            (context.FindShown() as TankBlockEntity)?.Shown.Tick();
    }
}
