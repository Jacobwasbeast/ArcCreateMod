using System;
using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Decoration.Copper;

internal static class CopperAging
{
    private const float TickChance = 0.05688889f;
    private const float FirstStageChance = 0.75f;
    private const int Range = 4;

    private static readonly Dictionary<Block, Block> s_older = new();
    private static readonly Dictionary<Block, Block> s_younger = new();
    private static readonly Dictionary<Block, Block> s_waxed = new();
    private static readonly Dictionary<Block, Block> s_bare = new();

    internal static void LinkStages(Block younger, Block older)
    {
        s_older.Add(younger, older);
        s_younger.Add(older, younger);
    }

    internal static void LinkWax(Block bare, Block waxed)
    {
        s_waxed.Add(bare, waxed);
        s_bare.Add(waxed, bare);
    }

    internal static BlockState FindOlder(BlockState state) => Convert(state, s_older);

    internal static BlockState FindYounger(BlockState state) => Convert(state, s_younger);

    internal static BlockState FindWaxed(BlockState state) => Convert(state, s_waxed);

    internal static BlockState FindBare(BlockState state) => Convert(state, s_bare);

    internal static void Tick(Level level, BlockPos pos, BlockState state, CopperStage stage, Random random)
    {
        if (random.NextFloat() >= TickChance)
            return;
        BlockState older = FindOlder(state);
        if (older != null && random.NextFloat() < FindChance(level, pos, stage))
            level.SetBlock(pos, older, Block.UpdateAll, false);
    }

    private static float FindChance(Level level, BlockPos pos, CopperStage stage)
    {
        int same = 0;
        int older = 0;
        for (int x = -Range; x <= Range; x++)
        for (int y = Math.Abs(x) - Range; y <= Range - Math.Abs(x); y++)
        {
            int depth = Range - Math.Abs(x) - Math.Abs(y);
            for (int z = -depth; z <= depth; z++)
            {
                if (x == 0 && y == 0 && z == 0)
                    continue;
                if (level.GetBlockState(pos.Offset(x, y, z)).GetBlock() is not IWeathering beside)
                    continue;
                if (beside.Stage < stage)
                    return 0.0f;
                if (beside.Stage > stage)
                    older++;
                else
                    same++;
            }
        }

        float share = (older + 1) / (float)(older + same + 1);
        return share * share * (stage == CopperStage.Unaffected ? FirstStageChance : 1.0f);
    }

    private static BlockState Convert(BlockState state, Dictionary<Block, Block> links)
    {
        Block block = state.GetBlock();
        return links.TryGetValue(block, out Block linked)
            ? linked.GetBlockState(block.ConvertBlockStateToLegacyData(state))
            : null;
    }
}
