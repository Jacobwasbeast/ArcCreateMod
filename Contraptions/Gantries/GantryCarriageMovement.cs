using ArcCreate.Contraptions.Movement;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Contraptions.Gantries;

internal sealed class GantryCarriageMovement : BlockMovement
{
    public override bool IsSticky(BlockState state, Direction side)
    {
        return side == FacingKineticBlock.FacingOf(state);
    }

    public override void AddLinked(StructureSearch search, BlockPos pos, BlockState state)
    {
        search.Add(pos.Relative(FacingKineticBlock.FacingOf(state)));
        DirectionAxis axis = ((KineticBlock)state.GetBlock()).GetRotationAxis(state);
        AddShaft(search, pos.Relative(AxisMath.Positive(axis)), axis);
        AddShaft(search, pos.Relative(AxisMath.Positive(axis).GetOpposite()), axis);
    }

    private static void AddShaft(StructureSearch search, BlockPos pos, DirectionAxis axis)
    {
        BlockState state = search.Level.GetBlockState(pos);
        if (GantryShaftBlock.IsShaft(state) && FacingKineticBlock.FacingOf(state).Axis == axis)
            search.Add(pos);
    }
}
