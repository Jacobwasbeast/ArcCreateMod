using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;

namespace ArcCreate.Schematics.Printing;

internal static class BlockReset
{
    private static readonly HashSet<string> s_grown = new() { "age", "honey_level", "hatch_level", "stage" };
    private static readonly HashSet<string> s_switched = new() { "extended", "waterlogged" };

    internal static BlockState Of(BlockState state)
    {
        Block block = state.GetBlock();
        if (block == Blocks.Cauldron || block == Blocks.Composter)
            return block.DefaultBlockState;
        foreach (Property property in state.GetProperties())
            if (property is AbstractProperty<int> count && s_grown.Contains(property.GetName()))
                state = state.SetValue(count, 0);
            else if (property is AbstractProperty<bool> flag && s_switched.Contains(property.GetName()))
                state = state.SetValue(flag, false);
        return state;
    }
}
