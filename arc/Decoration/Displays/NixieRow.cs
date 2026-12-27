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
