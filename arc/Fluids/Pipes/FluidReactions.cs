using Arc.Api.Transfer;
using ArcCreate.Fluids.Liquids;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Fluids.Pipes;

internal static class FluidReactions
{
    internal static void Collide(Level level, BlockPos pos, FluidVariant first, FluidVariant second)
    {
        level.DestroyBlock(pos, true);
        if (Harden(first.Fluid, second.Fluid) is { } made)
            level.SetBlock(pos, made.DefaultBlockState, Block.UpdateAll, false);
    }

    internal static void Spill(Level level, BlockPos pos, FluidVariant fluid)
    {
        if (!level.HasChunkAt(pos))
            return;
        BlockState state = level.GetBlockState(pos);
        if (WorldFluid.FluidOf(state) is not { } present || Harden(present, fluid.Fluid) is not { } made)
            return;
        if (WorldFluid.IsSource(state))
        {
            if (present == Blocks.Lava)
                made = fluid.Fluid == Blocks.Water ? Blocks.Obsidian : null;
            else if (present == Blocks.Water)
                made = Blocks.Stone;
        }

        if (made != null)
            level.SetBlock(pos, made.DefaultBlockState, Block.UpdateAll, false);
    }

    private static Block Harden(LiquidBlock first, LiquidBlock second)
    {
        if (first != Blocks.Lava && second != Blocks.Lava)
            return null;
        LiquidBlock cooling = first == Blocks.Lava ? second : first;
        if (cooling == Blocks.Water)
            return Blocks.Cobblestone;
        return (cooling as ThickFluidBlock)?.LavaStone;
    }
}
