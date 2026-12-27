using ArcCreate.Kinetics;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Pulleys;

internal static class RopeLine
{
    private const int QuietUpdate = (int)(UpdateFlag.Clients | UpdateFlag.NoObservers);

    internal static bool IsRope(BlockState state) => state.GetBlock() is RopeBlock;

    internal static bool IsWhole(Level level, BlockPos pos, RopeBlock rope)
    {
        Block above = level.GetBlockState(pos.Above()).GetBlock();
        return above is RopePulleyBlock or RopeBlock { IsEnd: false } &&
               (rope.IsEnd || IsRope(level.GetBlockState(pos.Below())));
    }

    internal static int Measure(Level level, BlockPos pulley)
    {
        int length = 0;
        while (length < ContraptionSettings.LongestRope.Value && IsRope(level.GetBlockState(pulley.Below(length + 1))))
            length++;
        return length;
    }

    internal static void Remove(Level level, BlockPos pulley, int length)
    {
        for (int i = length; i > 0; i--)
            level.SetBlock(pulley.Below(i), Blocks.Air.DefaultBlockState, QuietUpdate, false);
    }

    internal static void Lay(Level level, BlockPos pulley, int length)
    {
        for (int i = length; i > 0; i--)
        {
            BlockPos pos = pulley.Below(i);
            BlockState replaced = level.GetBlockState(pos);
            if (replaced.GetBlock().IsIndestructible())
                continue;
            level.DestroyBlock(pos, !Collision.Exists(level, pos));
            RopeBlock rope = i == length ? CreateContraptions.PulleyMagnet : CreateContraptions.Rope;
            level.SetBlock(pos, rope.DefaultBlockState, QuietUpdate, false);
        }
    }

    internal static void Break(Level level, BlockPos broken)
    {
        BlockPos top = broken;
        while (IsRope(level.GetBlockState(top.Above())))
            top = top.Above();
        BlockPos bottom = broken;
        while (IsRope(level.GetBlockState(bottom.Below())))
            bottom = bottom.Below();
        (level.GetBlockEntity(top.Above()) as RopePulleyBlockEntity)?.OnLineBroken();
        for (BlockPos pos = top; pos.Y >= bottom.Y; pos = pos.Below())
        {
            level.LevelEvent(LevelEvent.ParticlesDestroyBlock, pos, Block.GetStateId(level.GetBlockState(pos)));
            level.SetBlock(pos, Blocks.Air.DefaultBlockState, QuietUpdate, false);
        }

        level.BlockUpdated(bottom, Blocks.Air, true);
    }
}
