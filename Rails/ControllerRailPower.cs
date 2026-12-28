using System;
using ConsolesForever.Blocks.States;
using ConsolesForever.Blocks.Transport;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rails;

internal static class ControllerRailPower
{
    private const int SearchLength = 15;
    private const int Reach = 8;

    internal static int Find(Level level, BlockPos pos)
    {
        int power = level.GetBestNeighborSignal(pos);
        if (power != 0)
            return power;
        (int ahead, int aheadPower) = Search(level, pos, false);
        (int behind, int behindPower) = Search(level, pos, true);
        if (ahead > Reach && behind > Reach)
            return 0;
        if (behindPower == 0 && ahead <= Reach)
            return aheadPower;
        if (aheadPower == 0 && behind <= Reach)
            return behindPower;
        if (behindPower == 0 || aheadPower == 0)
            return 0;
        return (int)Math.Ceiling((behindPower * ahead + aheadPower * behind) / (double)(ahead + behind));
    }

    private static (int Distance, int Power) Search(Level level, BlockPos pos, bool isBackwards)
    {
        int distance = 0;
        int power = 0;
        while (distance < SearchLength && power == 0 && FindNext(level, pos, isBackwards) is BlockPos next)
        {
            distance++;
            pos = next;
            power = level.GetBestNeighborSignal(next);
        }

        return (distance, power);
    }

    private static BlockPos? FindNext(Level level, BlockPos from, bool isBackwards)
    {
        BlockState state = level.GetBlockState(from);
        if (state.GetBlock() is not ControllerRailBlock)
            return null;
        Direction push = ControllerRailBlock.GetPush(state);
        BlockPos beside = from.Relative(isBackwards ? push.GetOpposite() : push);
        if (Continues(level, beside, push))
            return beside;
        if (Continues(level, beside.Below(), push))
            return beside.Below();
        bool climbs = state.GetValue(PoweredRailBlock.Shape).IsAscending();
        return climbs && Continues(level, beside.Above(), push) ? beside.Above() : null;
    }

    private static bool Continues(Level level, BlockPos pos, Direction push)
    {
        BlockState state = level.GetBlockState(pos);
        return state.GetBlock() is ControllerRailBlock && ControllerRailBlock.GetPush(state) == push;
    }
}
