using ArcCreate.Contraptions.Movement;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Pistons;

internal sealed class PistonPartMovement : BlockMovement
{
    public override bool IsNotSupportive(BlockState state, Direction side)
    {
        return side.Axis != TurnableBlock.FacingOf(state).Axis;
    }

    public override void AddLinked(StructureSearch search, BlockPos pos, BlockState state)
    {
        Direction facing = TurnableBlock.FacingOf(state);
        bool isHead = state.GetBlock() is PistonHeadBlock;
        AddPart(search, pos, facing.GetOpposite());
        if (!isHead)
            AddPart(search, pos, facing);
        else if (PistonHeadBlock.IsSticky(state))
            search.Add(pos.Relative(facing));
    }

    private static void AddPart(StructureSearch search, BlockPos pos, Direction side)
    {
        BlockPos next = pos.Relative(side);
        BlockState state = search.Level.GetBlockState(next);
        if (PistonLine.IsPole(state, side.Axis) || PistonLine.IsHead(state, side) ||
            PistonLine.IsPiston(state, side) || PistonLine.IsPiston(state, side.GetOpposite()) &&
            state.GetValue(MechanicalPistonBlock.State) == PistonState.Extended)
            search.Add(next);
    }
}
