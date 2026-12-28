using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Portable;

internal sealed class InterfaceActor : ActorBehaviour
{
    private const double Reach = 1.85;
    private const double MostTilt = 0.5;
    private const int CellsAhead = 2;

    public override bool TicksWhileDisabled => true;
    public override bool DrawsItself => true;
    public override bool StartsStill => true;

    internal static void Refresh(ContraptionEntity contraption)
    {
        if (contraption.Contraption == null)
            return;
        foreach (ActorContext actor in contraption.Contraption.Actors)
            if (actor.Behaviour is InterfaceActor behaviour && behaviour.IsActive(actor) &&
                actor.Position is Vector3d position)
                behaviour.Visit(actor, position.ToBlockPos());
    }

    public override Vector3d GetReach(ActorContext context)
    {
        return Vector3d.StepOf(TurnableBlock.FacingOf(context.State)) * Reach;
    }

    public override void Visit(ActorContext context, BlockPos pos)
    {
        if (context.Level.IsClientSide || context.IsDisabled)
            return;
        MovedInterface moved = MovedInterface.Of(context);
        moved.Target = null;
        if (FindFacing(context) is not { } facing || Search(context, pos, facing) is not { } found)
            return;
        moved.Target = found.Pos;
        double away = System.Math.Abs((Vector3d.CentreOf(found.Pos) - context.Position.GetValueOrDefault())
            .Dot(Vector3d.StepOf(facing)));
        found.Link(context.Contraption.Entity, (float)(away + Reach - 1.0));
    }

    public override void Tick(ActorContext context)
    {
        MovedInterface moved = MovedInterface.Of(context);
        if (context.Level.IsClientSide)
            TickClient(context, moved);
        else
            TickServer(context, moved);
    }

    private static void TickClient(ActorContext context, MovedInterface moved)
    {
        moved.Extension.Tick();
        BlockPos pos = context.Position.GetValueOrDefault().ToBlockPos();
        if (context.IsDisabled || FindFacing(context) is not { } facing ||
            Search(context, pos, facing) is not { } found)
            moved.Extension.Aim(0.0f);
        else if (context.Contraption.IsStalled || context.Motion == Vector3d.Zero)
            moved.Extension.Aim(found.Distance / 2.0f);
    }

    private static void TickServer(ActorContext context, MovedInterface moved)
    {
        if (moved.Target is not BlockPos target || FindFacing(context) is not { } facing ||
            FindAt(context, target, facing) is not { } found)
        {
            moved.Target = null;
            context.Stalls = false;
            return;
        }

        Vector3d position = context.Position.GetValueOrDefault();
        Vector3d centre = Vector3d.CentreOf(target);
        if (!context.Stalls && (centre - position).LengthSquared < (centre - position - context.Motion).LengthSquared)
            context.Stalls = true;
        if (!found.IsLinked)
            found.Link(context.Contraption.Entity, found.Distance);
        found.Hold();
        if (found.IsDone)
            context.Stalls = false;
    }

    public override void SwitchOff(ActorContext context)
    {
        base.SwitchOff(context);
        MovedInterface.Of(context).Target = null;
    }

    public override void BeforeSave(ActorContext context)
    {
        if (context.Scratch is MovedInterface moved)
            moved.Save(context.Data);
    }

    private static InterfaceBlockEntity Search(ActorContext context, BlockPos pos, Direction facing)
    {
        for (int i = 0; i < CellsAhead; i++)
            if (FindAt(context, pos.Relative(facing, i), facing) is { } found)
                return found;
        return null;
    }

    private static InterfaceBlockEntity FindAt(ActorContext context, BlockPos pos, Direction facing)
    {
        Level level = context.Level;
        if (level.GetBlockEntity(pos) is not InterfaceBlockEntity { IsPowered: false } found)
            return null;
        BlockState state = level.GetBlockState(pos);
        return state.GetBlock() == context.State.GetBlock() && TurnableBlock.FacingOf(state) == facing.GetOpposite()
            ? found
            : null;
    }

    private static Direction FindFacing(ActorContext context)
    {
        Vector3d towards = context.Turn(Vector3d.StepOf(TurnableBlock.FacingOf(context.State)));
        Direction nearest = towards.GetNearest();
        return (towards - Vector3d.StepOf(nearest)).Length > MostTilt ? null : nearest;
    }
}
