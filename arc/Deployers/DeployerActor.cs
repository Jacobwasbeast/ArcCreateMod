using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Kinetics;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Deployers;

internal sealed class DeployerActor : ActorBehaviour
{
    private const double Reach = 2.0;
    private const int PunchInterval = 20;

    public override Vector3d GetReach(ActorContext context)
    {
        return Vector3d.StepOf(FacingKineticBlock.FacingOf(context.State)) * Reach;
    }

    public override void Visit(ActorContext context, BlockPos pos)
    {
        if (context.Level.IsClientSide)
            return;
        MovedDeployer deployer = MovedDeployer.Of(context);
        if (deployer.HoldsBlueprint)
        {
            context.Stalls = deployer.Printer is { } printer && !printer.Print(context, pos, deployer.Hand.Owner);
            return;
        }

        deployer.TakeItem(context);
        DeployerMode mode = MovedDeployer.GetMode(context.Block.Data);
        if (mode == DeployerMode.Punch || DeployerActions.IsUseful(deployer.Hand.Held, context.Level, pos, null))
            Work(context, deployer, pos, mode);
    }

    public override void Tick(ActorContext context)
    {
        if (context.Level.IsClientSide || !context.Stalls)
            return;
        MovedDeployer deployer = MovedDeployer.Of(context);
        if (deployer.Printer is { Waiting: { } waiting } printer)
        {
            context.Stalls = !printer.Print(context, waiting, deployer.Hand.Owner);
            return;
        }

        if (deployer.Hand.Target is not BlockPos target)
        {
            context.Stalls = false;
            return;
        }

        if (deployer.Pause++ < PunchInterval)
            return;
        Work(context, deployer, target, MovedDeployer.GetMode(context.Block.Data));
    }

    private static void Work(ActorContext context, MovedDeployer deployer, BlockPos target, DeployerMode mode)
    {
        Direction local = FacingKineticBlock.FacingOf(context.State);
        Direction facing = context.Turn(local);
        Direction front = facing.Axis == DirectionAxis.Y ? context.Turn(Direction.South) : facing;
        Vector3d centre = context.Position.GetValueOrDefault() - context.Turn(Vector3d.StepOf(local)) * Reach;
        deployer.Pause = 0;
        var laid = new LaidTracks(deployer.Hand);
        DeployerActions.Activate(context.Level, deployer.Hand, new Vec3(centre.X, centre.Y, centre.Z), target, facing,
            front.Axis == DirectionAxis.Y ? Direction.South : front, mode);
        laid.AwardOwner(context);
        deployer.PutAway(context);
        context.Stalls = deployer.Hand.Target != null;
    }

    public override void Stop(ActorContext context)
    {
        Level level = context.Level;
        if (level.IsClientSide)
            return;
        MovedDeployer deployer = MovedDeployer.Of(context);
        deployer.Hand.StopPunching(level);
        deployer.Write();
    }

    public override void SwitchOff(ActorContext context)
    {
        base.SwitchOff(context);
        if (!context.Level.IsClientSide)
            MovedDeployer.Of(context).Hand.StopPunching(context.Level);
    }

    public override void BeforeSave(ActorContext context)
    {
        if (context.Scratch is MovedDeployer deployer)
            deployer.Write();
    }
}
