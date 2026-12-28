using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;

namespace ArcCreate.Redstone.DisplayLinks.Targets;

internal static class TargetUpdates
{
    internal static void Send(BlockEntity target)
    {
        BlockState state = target.Level.GetBlockState(target.Pos);
        target.Level.BlockEntityChanged(target.Pos, target);
        target.Level.SendBlockUpdated(target.Pos, state, state, Block.UpdateClients, false);
    }
}
