using System;
using ArcCreate.Settings.Server;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.ChainConveyors;

internal static class ChainRules
{
    internal const string FullKey = KeyStart + "cannot_add_more_connections";
    internal const string NotEnoughKey = KeyStart + "not_enough_chains";
    internal const string ClearedKey = KeyStart + "selection_cleared";
    internal const string SelectSecondKey = KeyStart + "select_second";

    private const string KeyStart = "create.chain_conveyor.";
    private const double ShortestLink = 2.5;
    private const double WheelWidth = 1.5;

    internal static string FindProblem(Level level, Player player, BlockPos first, BlockPos second)
    {
        double distance = first.DistSqr(second);
        int longest = KineticSettings.LongestChain.Value;
        if (distance >= longest * longest)
            return KeyStart + "too_far";
        if (distance < ShortestLink * ShortestLink)
            return KeyStart + "too_close";
        BlockPos offset = second - first;
        double across = Math.Sqrt(offset.X * offset.X + offset.Z * offset.Z) - WheelWidth;
        if (across <= 0.0)
            return KeyStart + "cannot_connect_vertically";
        if (Math.Abs(offset.Y) > across)
            return KeyStart + "too_steep";
        if (level.GetBlockEntity(first) is not ChainConveyorBlockEntity source ||
            level.GetBlockEntity(second) is not ChainConveyorBlockEntity target)
            return KeyStart + "blocks_invalid";
        if (source.IsFull || target.IsFull)
            return FullKey;
        if (target.IsLinkedTo(first - second))
            return KeyStart + "already_connected";
        return ChainSupply.Has(player, ChainLink.GetCost(offset)) ? null : NotEnoughKey;
    }
}
