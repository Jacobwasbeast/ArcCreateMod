using ArcCreate.Contraptions.Movement;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Bearings;

internal sealed class BearingMovement : FrontedMovement
{
    public override bool IsAllowed(Level level, BlockPos pos, BlockState state)
    {
        return level.GetBlockEntity(pos) is not BearingBlockEntity { IsRunning: true } &&
               base.IsAllowed(level, pos, state);
    }

    public override bool IsSticky(BlockState state, Direction side)
    {
        return side == FacingKineticBlock.FacingOf(state);
    }

    public override void AddLinked(StructureSearch search, BlockPos pos, BlockState state)
    {
        search.Add(pos.Relative(FacingKineticBlock.FacingOf(state)));
    }
}
