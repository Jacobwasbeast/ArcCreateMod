using ArcCreate.Breaking;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Drills;

public sealed class DrillBlockEntity : BreakingBlockEntity
{
    protected override BlockPos Target => Pos.Relative(FacingKineticBlock.FacingOf(GetState()));

    public override ulong GetType() => CreateMachines.DrillType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new DrillBlockEntity();
        Clone(copy);
        return copy;
    }

    protected override void Break(BlockPos pos, BlockState state)
    {
        if (StoneCollector.Find(Level, pos) is not { } collector ||
            StoneGenerator.FindProduct(Level, pos) != state)
        {
            base.Break(pos, state);
            return;
        }

        foreach (ItemInstance drop in BlockDrops.Collect(Level, pos, state))
            collector.Insert(drop);
        Level.LevelEvent(LevelEvent.ParticlesDestroyBlock, pos, Block.GetStateId(state));
    }
}
