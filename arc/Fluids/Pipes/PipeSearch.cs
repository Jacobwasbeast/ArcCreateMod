using Arc.Api.Transfer;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Fluids.Pipes;

internal static class PipeSearch
{
    internal static PipeFlow Find(Level level, BlockPos pos)
    {
        return level.HasChunkAt(pos) && level.GetBlockEntity(pos) is IPipe { Flow: { IsGone: false } pipe }
            ? pipe
            : null;
    }

    internal static bool IsOpenAt(BlockState state, Direction side)
    {
        return state.GetBlock() is IPipeBlock block && block.IsOpenAt(state, side);
    }

    internal static bool HasStorage(Level level, BlockPos pos, Direction side)
    {
        return FluidStorage.Sided.Find(level, pos, side) != null;
    }

    internal static bool CanConnect(Level level, BlockPos neighbour, Direction side)
    {
        BlockState state = level.GetBlockState(neighbour);
        return state.GetBlock() is PipeBlock || IsOpenAt(state, side.GetOpposite()) || WorldFluid.IsCauldron(state) ||
               HasStorage(level, neighbour, side.GetOpposite());
    }

    internal static bool IsOpenEnd(Level level, BlockPos pos, Direction side)
    {
        BlockPos next = pos.Relative(side);
        BlockState state = level.GetBlockState(next);
        if (IsOpenAt(state, side.GetOpposite()) || !WorldFluid.IsOpen(level, next, state))
            return false;
        return WorldFluid.IsCauldron(state) || !HasStorage(level, next, side.GetOpposite());
    }

    internal static PipeEnd FindEnd(PipeFlow pipe, Direction side, OpenEnd last)
    {
        Level level = pipe.Level;
        BlockPos next = pipe.Pos.Relative(side);
        if (!level.HasChunkAt(next))
            return null;
        if (IsOpenEnd(level, pipe.Pos, side))
            return last ?? new OpenEnd(pipe, side);
        if (HasStorage(level, next, side.GetOpposite()))
            return new StorageEnd(level, next, side.GetOpposite());
        return Find(level, next) == null ? PipeEnd.Blocked : new NeighbourEnd(level, next, side.GetOpposite());
    }
}
