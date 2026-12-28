using Arc.Api.Transfer;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Fluids.Spouts;

public interface ISpoutTarget
{
    long GetAmount(Level level, BlockPos pos, BlockState state, FluidVariant fluid);

    void Fill(Level level, BlockPos pos, BlockState state);
}
