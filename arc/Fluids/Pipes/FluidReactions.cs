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
        if (IsPair(first.Fluid, second.Fluid))
            level.SetBlock(pos, Blocks.Cobblestone.DefaultBlockState, Block.UpdateAll, false);
    }

    internal static void Spill(Level level, BlockPos pos, FluidVariant fluid)
    {
        if (!level.HasChunkAt(pos))
            return;
        BlockState state = level.GetBlockState(pos);
        if (WorldFluid.FluidOf(state) is not { } present || !IsPair(present, fluid.Fluid))
            return;
        Block made = Blocks.Cobblestone;
        if (WorldFluid.IsSource(state))
            made = present == Blocks.Lava ? Blocks.Obsidian : Blocks.Stone;
        level.SetBlock(pos, made.DefaultBlockState, Block.UpdateAll, false);
    }

    private static bool IsPair(LiquidBlock first, LiquidBlock second)
    {
        return first == Blocks.Lava && HardensLava(second) || second == Blocks.Lava && HardensLava(first);
    }

    private static bool HardensLava(LiquidBlock fluid)
    {
        return fluid == Blocks.Water || fluid is ThickFluidBlock;
    }
}
