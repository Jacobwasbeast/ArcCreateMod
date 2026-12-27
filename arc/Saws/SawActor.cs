using ArcCreate.Breaking;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Saws;

internal sealed class SawActor : BreakingActor
{
    private const double Reach = 0.65;
    private const double ThrowSlowdown = 20.0;

    protected override MachineDamage Damage => MachineDamage.Saw;

    public override bool IsActive(ActorContext context)
    {
        return base.IsActive(context) &&
               !context.IsHeadedTowards(FacingKineticBlock.FacingOf(context.State).GetOpposite());
    }

    public override Vector3d GetReach(ActorContext context)
    {
        return Vector3d.StepOf(FacingKineticBlock.FacingOf(context.State)) * Reach;
    }

    internal static bool IsUpright(ActorContext context)
    {
        return context.Turn(FacingKineticBlock.FacingOf(context.State)).Axis != DirectionAxis.Y;
    }

    protected override bool IsPlacedToBreak(ActorContext context) => IsUpright(context);

    protected override bool CanBreak(Level level, BlockPos pos, BlockState state)
    {
        return base.CanBreak(level, pos, state) && SawRules.CanSaw(state);
    }

    protected override void OnBroken(ActorContext context, BlockPos pos, BlockState state)
    {
        if (!SawRules.IsLeaf(state))
            TreeCutter.Find(context.Level, pos, state).Cut(context.Level, (at, drop) => Collect(context, at, drop));
    }

    private static void Collect(ActorContext context, BlockPos from, ItemInstance stack)
    {
        if (ActorItems.Store(context, stack))
            return;
        Vector3d at = Vector3d.CentreOf(from);
        double distance = context.Position is Vector3d position ? (at - position).Length : 1.0;
        Vector3d motion = context.LocalMotion * (distance / ThrowSlowdown);
        DroppedItems.Drop(context.Level, new Vec3(at.X, at.Y, at.Z), stack, new Vec3(motion.X, motion.Y, motion.Z));
    }
}
