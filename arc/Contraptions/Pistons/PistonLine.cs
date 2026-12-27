using ArcCreate.Settings.Server;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Pistons;

internal static class PistonLine
{

    internal static bool IsPole(BlockState state, DirectionAxis axis)
    {
        return state.GetBlock() is PistonPoleBlock && PistonPoleBlock.FacingOf(state).Axis == axis;
    }

    internal static bool IsHead(BlockState state, Direction facing)
    {
        return state.GetBlock() is PistonHeadBlock && PistonHeadBlock.FacingOf(state) == facing;
    }

    internal static bool IsPiston(BlockState state, Direction facing)
    {
        return state.GetBlock() is MechanicalPistonBlock && MechanicalPistonBlock.FacingOf(state) == facing;
    }

    internal static int? FindPoleLength(Level level, BlockPos pole, DirectionAxis axis)
    {
        int length = 1;
        bool isFound = false;
        foreach (Direction side in Direction.Values)
        {
            if (side.Axis != axis)
                continue;
            BlockPos end = FindEnd(level, pole, side);
            length += AxisSteps(pole, end, side) - 1;
            isFound |= level.GetBlockState(end).GetBlock() is MechanicalPistonBlock;
        }

        return isFound ? length : null;
    }

    internal static void BreakAround(Level level, BlockPos piston, Direction facing, bool drops)
    {
        BlockPos head = FindEnd(level, piston, facing);
        if (IsHead(level.GetBlockState(head), facing))
            Break(level, piston.Relative(facing), facing, AxisSteps(piston, head, facing), piston, drops);
        Direction back = facing.GetOpposite();
        Break(level, piston.Relative(back), back, AxisSteps(piston, FindEnd(level, piston, back), back) - 1, piston,
            drops);
    }

    internal static void Collapse(Level level, BlockPos broken, DirectionAxis axis, bool drops)
    {
        foreach (Direction facing in Direction.Values)
        {
            if (facing.Axis != axis)
                continue;
            BlockPos head = IsHead(level.GetBlockState(broken), facing) ? broken : FindEnd(level, broken, facing);
            BlockPos piston = FindEnd(level, broken, facing.GetOpposite());
            BlockState pistonState = level.GetBlockState(piston);
            if (!IsHead(level.GetBlockState(head), facing) || !IsPiston(pistonState, facing))
                continue;
            Break(level, piston.Relative(facing), facing, AxisSteps(piston, head, facing), broken, drops);
            level.SetBlockAndUpdate(piston, pistonState.SetValue(MechanicalPistonBlock.State, PistonState.Retracted));
            (level.GetBlockEntity(piston) as MechanicalPistonBlockEntity)?.OnLineBroken();
            return;
        }
    }

    private static BlockPos FindEnd(Level level, BlockPos from, Direction towards)
    {
        BlockPos pos = from.Relative(towards);
        for (int i = 1; i < ContraptionSettings.MostPoles.Value && IsPole(level.GetBlockState(pos), towards.Axis); i++)
            pos = pos.Relative(towards);
        return pos;
    }

    private static int AxisSteps(BlockPos from, BlockPos to, Direction towards)
    {
        BlockPos offset = to - from;
        return offset.X * towards.StepX + offset.Y * towards.StepY + offset.Z * towards.StepZ;
    }

    private static void Break(Level level, BlockPos first, Direction towards, int count, BlockPos except, bool drops)
    {
        BlockPos pos = first;
        for (int i = 0; i < count; i++, pos = pos.Relative(towards))
            if (pos != except)
                level.DestroyBlock(pos, drops);
    }
}
