using Arc.Api.Transfer;
using ArcCreate.Brackets;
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

    internal static DirectionAxis FindStraightAxis(BlockState state)
    {
        DirectionAxis along = null;
        foreach (Direction side in Direction.Values)
        {
            if (!IsOpenAt(state, side))
                continue;
            if (along != null && along != side.Axis || !IsOpenAt(state, side.GetOpposite()))
                return null;
            along = side.Axis;
        }

        return along;
    }

    internal static bool HasStorage(Level level, BlockPos pos, Direction side)
    {
        return FluidStorage.Sided.Find(level, pos, side) != null;
    }

    internal static bool CanConnect(Level level, BlockPos neighbour, Direction side)
    {
        BlockState state = level.GetBlockState(neighbour);
        if (state.GetBlock() is PipeBlock)
            return !BracketSlot.IsBraced(level, neighbour) || FindStraightAxis(state) == side.Axis;
        return IsOpenAt(state, side.GetOpposite()) || WorldFluid.IsCauldron(state) ||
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
