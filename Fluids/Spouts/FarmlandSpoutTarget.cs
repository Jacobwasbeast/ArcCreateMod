using Arc.Api.Transfer;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Fluids.Spouts;

internal sealed class FarmlandSpoutTarget : ISpoutTarget
{
    private const int Wettest = 7;
    private const long Amount = 100 * FluidUnits.Smallest;

    public long GetAmount(Level level, BlockPos pos, BlockState state, FluidVariant fluid)
    {
        return fluid.Fluid == Blocks.Water && state.GetValue(FarmBlock.Moisture) < Wettest ? Amount : 0;
    }

    public void Fill(Level level, BlockPos pos, BlockState state)
    {
        level.SetBlock(pos, state.SetValue(FarmBlock.Moisture, state.GetValue(FarmBlock.Moisture) + 1),
            Block.UpdateAll, false);
    }
}
