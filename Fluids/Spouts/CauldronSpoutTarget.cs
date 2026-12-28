using System;
using Arc.Api.Transfer;
using ArcCreate.Fluids.Pipes;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Fluids.Spouts;

internal sealed class CauldronSpoutTarget : ISpoutTarget
{
    private const int BottleLevels = 2;
    private const long Amount = FluidConstants.Bucket / 4;

    public long GetAmount(Level level, BlockPos pos, BlockState state, FluidVariant fluid)
    {
        return fluid.Fluid == Blocks.Water && state.GetValue(CauldronBlock.Level) < WorldFluid.FullCauldron &&
               WorldFluid.HasPlainWater(level, pos)
            ? Amount
            : 0;
    }

    public void Fill(Level level, BlockPos pos, BlockState state)
    {
        int filled = Math.Min(state.GetValue(CauldronBlock.Level) + BottleLevels, WorldFluid.FullCauldron);
        ((CauldronBlock)state.GetBlock()).SetWaterLevel(level, pos, state, filled);
    }
}
