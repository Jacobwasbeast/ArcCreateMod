using ArcCreate.Breaking;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Drills;

internal sealed class DrillActor : BreakingActor
{
    private const double Reach = 0.65;

    protected override MachineDamage Damage => MachineDamage.Drill;

    public override bool IsActive(ActorContext context) => base.IsActive(context) && !IsPulledBack(context);

    internal static bool IsPulledBack(ActorContext context)
    {
        return context.IsHeadedTowards(FacingKineticBlock.FacingOf(context.State).GetOpposite());
    }

    public override Vector3d GetReach(ActorContext context)
    {
        return Vector3d.StepOf(FacingKineticBlock.FacingOf(context.State)) * Reach;
    }

    protected override bool CanBreak(Level level, BlockPos pos, BlockState state)
    {
        return base.CanBreak(level, pos, state) && Collision.Exists(level, pos);
    }

    protected override void TickClient(ActorContext context) => ActorSpin.Of(context).Turn(context.AnimationSpeed);
}
