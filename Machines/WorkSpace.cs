using ArcCreate.Belts;
using ArcCreate.Logistics.Depots;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Machines;

internal static class WorkSpace
{
    private const int Gap = 2;

    internal static bool IsAt(Level level, BlockPos pos, Direction clicked)
    {
        BlockState state = level.GetBlockState(pos);
        return clicked == Direction.UP && (state.GetBlock() is BasinBlock || level.GetBlockEntity(pos) is IDepot ||
                                           BeltBlock.IsBelt(state) &&
                                           BeltBlock.SlopeOf(state) == BeltSlope.Horizontal);
    }

    internal static BlockPos? FindPlaceAbove(Level level, BlockPos pos)
    {
        BlockPos above = pos.Above(Gap);
        return level.GetBlockState(above).GetBlock().MayReplaceWithPlace(level, above) ? above : null;
    }
}
