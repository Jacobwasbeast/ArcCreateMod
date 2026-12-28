using ArcCreate.Contraptions.Movement;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Contraptions.Gantries;

internal sealed class GantryShaftMovement : BlockMovement
{
    public override void AddLinked(StructureSearch search, BlockPos pos, BlockState state)
    {
        Direction facing = FacingKineticBlock.FacingOf(state);
        foreach (Direction side in Direction.Values)
        {
            BlockPos next = pos.Relative(side);
            BlockState nextState = search.Level.GetBlockState(next);
            Direction needed = side.Axis == facing.Axis ? facing : side;
            bool isLinked = side.Axis == facing.Axis
                ? GantryShaftBlock.IsShaft(nextState)
                : nextState.GetBlock() is GantryCarriageBlock;
            if (isLinked && FacingKineticBlock.FacingOf(nextState) == needed)
                search.Add(next);
        }
    }
}
