using ArcCreate.Contraptions.Movement;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Pistons;

internal sealed class PistonMovement : BlockMovement
{
    public override bool IsAllowed(Level level, BlockPos pos, BlockState state)
    {
        return state.GetValue(MechanicalPistonBlock.State) != PistonState.Moving &&
               base.IsAllowed(level, pos, state);
    }

    public override bool IsSticky(BlockState state, Direction side)
    {
        return state.GetBlock() is MechanicalPistonBlock { IsSticky: true } &&
               side == MechanicalPistonBlock.FacingOf(state);
    }

    public override void AddLinked(StructureSearch search, BlockPos pos, BlockState state)
    {
        Direction facing = MechanicalPistonBlock.FacingOf(state);
        BlockPos behind = pos.Relative(facing.GetOpposite());
        if (PistonLine.IsPole(search.Level.GetBlockState(behind), facing.Axis))
            search.Add(behind);
        if (state.GetValue(MechanicalPistonBlock.State) == PistonState.Extended ||
            state.GetBlock() is MechanicalPistonBlock { IsSticky: true })
            search.Add(pos.Relative(facing));
    }
}
