using System;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration.Displays;

internal static class NixieRow
{
    internal static void ShowText(Level level, BlockPos within, string text)
    {
        BlockState state = level.GetBlockState(within);
        BlockPos pos = FindStart(level, within, state);
        for (int index = 0; NixieTubeBlock.IsAlike(state, level.GetBlockState(pos)); index++)
        {
            if (level.GetBlockEntity(pos) is NixieTubeBlockEntity tube)
                tube.ShowText(text, index);
            pos = pos.Relative(NixieTubeBlock.GetReadingDirection(state));
        }
    }

    internal static AABB GetBounds(Level level, BlockPos within)
    {
        BlockState state = level.GetBlockState(within);
        BlockPos start = FindStart(level, within, state);
        BlockPos end = start.Relative(NixieTubeBlock.GetReadingDirection(state), CountTubes(level, within) - 1);
        AABB shape = state.GetBlock().GetShape(state, level, within);
        AABB first = shape.Move(start);
        AABB last = shape.Move(end);
        return AABB.NewTemp(Math.Min(first.MinX, last.MinX), Math.Min(first.MinY, last.MinY),
            Math.Min(first.MinZ, last.MinZ), Math.Max(first.MaxX, last.MaxX), Math.Max(first.MaxY, last.MaxY),
            Math.Max(first.MaxZ, last.MaxZ));
    }

    internal static int CountTubes(Level level, BlockPos within)
    {
        BlockState state = level.GetBlockState(within);
        BlockPos start = FindStart(level, within, state);
        int count = 0;
        while (NixieTubeBlock.IsAlike(state,
                   level.GetBlockState(start.Relative(NixieTubeBlock.GetReadingDirection(state), count))))
            count++;
        return count;
    }

    internal static void Dye(Level level, BlockPos within, NixieTubeBlock dyed)
    {
        BlockState state = level.GetBlockState(within);
        BlockPos pos = FindStart(level, within, state);
        for (; NixieTubeBlock.IsAlike(state, level.GetBlockState(pos));
             pos = pos.Relative(NixieTubeBlock.GetReadingDirection(state)))
        {
            if (level.GetBlockState(pos).GetBlock() == dyed)
                continue;
            var old = level.GetBlockEntity(pos) as NixieTubeBlockEntity;
            level.SetBlock(pos, dyed.CopyPlace(state), Block.UpdateAll, false);
            if (old != null && level.GetBlockEntity(pos) is NixieTubeBlockEntity tube)
                tube.CopyShown(old);
        }
    }

    private static BlockPos FindStart(Level level, BlockPos pos, BlockState state)
    {
        Direction back = NixieTubeBlock.GetReadingDirection(state).GetOpposite();
        while (NixieTubeBlock.IsAlike(state, level.GetBlockState(pos.Relative(back))))
            pos = pos.Relative(back);
        return pos;
    }
}
