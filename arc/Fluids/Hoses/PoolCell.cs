using ArcCreate.Fluids.Pipes;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Fluids.Hoses;

internal readonly struct PoolCell
{
    private const int QuietUpdate = (int)(UpdateFlag.Clients | UpdateFlag.NoObservers);

    private readonly bool _isLogged;

    private PoolCell(BlockState state, bool isLogged)
    {
        _isLogged = isLogged;
        State = state;
        Fluid = WorldFluid.FluidOf(state);
    }

    internal BlockState State { get; }
    internal LiquidBlock Fluid { get; }
    internal bool IsSource => WorldFluid.IsSource(State);

    internal static PoolCell At(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        return state.GetMaterial().IsLiquid()
            ? new PoolCell(state, false)
            : new PoolCell(level.GetExtraBlockState(pos), true);
    }

    internal bool Holds(LiquidBlock fluid) => IsSource && Fluid == fluid;

    internal void Empty(Level level, BlockPos pos)
    {
        if (_isLogged)
            level.SetExtraBlock(pos, Blocks.Air.DefaultBlockState, QuietUpdate, false);
        else
            level.SetBlock(pos, Blocks.Air.DefaultBlockState, QuietUpdate, false);
        if (_isLogged)
            RemoveUnsupported(level, pos);
        if (At(level, pos.Above()).Fluid == null)
            RemoveUnsupported(level, pos.Above());
    }

    internal static void Fill(Level level, BlockPos pos, LiquidBlock fluid)
    {
        BlockState state = level.GetBlockState(pos);
        Block block = state.GetBlock();
        if (block.IsWaterBlocking() && !state.GetMaterial().IsLiquid())
        {
            level.SetExtraBlock(pos, fluid.DefaultBlockState, QuietUpdate, false);
            return;
        }

        if (!state.GetMaterial().IsLiquid())
            block.SpawnResources(level, pos, state, 0);
        level.SetBlock(pos, fluid.DefaultBlockState, QuietUpdate, false);
    }

    private static void RemoveUnsupported(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        if (state.GetMaterial() != Material.Air && !state.GetBlock().CanSurvive(level, pos, state))
            level.SetBlock(pos, Blocks.Air.DefaultBlockState, QuietUpdate, false);
    }
}
