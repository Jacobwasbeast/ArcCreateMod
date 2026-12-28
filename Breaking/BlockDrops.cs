using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Breaking;

internal static class BlockDrops
{
    internal static List<ItemInstance> Caught { get; private set; }

    internal static List<ItemInstance> Destroy(Level level, BlockPos pos, BlockState state, float effectChance = 1.0f)
    {
        if (level.Random.NextFloat() < effectChance)
            level.LevelEvent(LevelEvent.ParticlesDestroyBlock, pos, Block.GetStateId(state));
        List<ItemInstance> drops = Collect(level, pos, state);
        level.SetBlock(pos, Blocks.Air.DefaultBlockState, Block.UpdateAll, false);
        return drops;
    }

    internal static List<ItemInstance> Collect(Level level, BlockPos pos, BlockState state)
    {
        List<ItemInstance> drops = Begin();
        try
        {
            state.GetBlock().SpawnResources(level, pos, state, 0);
        }
        finally
        {
            End();
        }

        return drops;
    }

    internal static List<ItemInstance> Begin()
    {
        Caught = new List<ItemInstance>();
        return Caught;
    }

    internal static void End() => Caught = null;
}
