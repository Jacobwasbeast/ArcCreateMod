using ArcCreate.Contraptions.Actors;
using ArcCreate.Trains.Carriages;

namespace ArcCreate.Trains.Driving;

internal sealed class TrainControlsActor : ActorBehaviour
{
    public override bool CanBeSwitched => false;

    public override void Tick(ActorContext context)
    {
        if (!context.Level.IsClientSide || context.Contraption.Entity is not CarriageEntity body)
            return;
        if (context.Scratch is not ControlLevers levers)
            context.Scratch = levers = new ControlLevers();
        levers.Tick(DriveSession.Find(body, context.Block.Pos), context.Motion.Length);
    }
}
