using System;
using System.Collections.Generic;
using ArcCreate.Breaking;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Saws;

internal sealed class Tree
{
    private const float AttachmentEffects = 1.0f / 32.0f;
    private const float LogEffects = 1.0f / 2.0f;
    private const float LeafEffects = 1.0f / 8.0f;

    internal List<BlockPos> Logs { get; } = new();
    internal List<BlockPos> Leaves { get; } = new();
    internal List<BlockPos> Attachments { get; } = new();

    internal void Cut(Level level, Action<BlockPos, ItemInstance> drop)
    {
        Cut(level, Attachments, AttachmentEffects, drop);
        Cut(level, Logs, LogEffects, drop);
        Cut(level, Leaves, LeafEffects, drop);
    }

    private static void Cut(Level level, List<BlockPos> blocks, float effectChance, Action<BlockPos, ItemInstance> drop)
    {
        foreach (BlockPos pos in blocks)
        {
            BlockState state = level.GetBlockState(pos);
            if (state.GetMaterial() == Material.Air)
                continue;
            foreach (ItemInstance stack in BlockDrops.Destroy(level, pos, state, effectChance))
                drop(pos, stack);
        }
    }
}
