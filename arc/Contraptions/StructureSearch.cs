using System.Collections.Generic;
using ArcCreate.Contraptions.Movement;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions;

public sealed class StructureSearch
{
    internal const int MaxBlocks = 2048;

    private readonly Contraption _contraption;
    private readonly Direction _pushed;
    private readonly Queue<BlockPos> _frontier = new();
    private readonly HashSet<BlockPos> _seen = new();

    internal StructureSearch(Contraption contraption, Level level, Direction pushed)
    {
        _contraption = contraption;
        _pushed = pushed;
        Level = level;
    }

    public Level Level { get; }

    public void Add(BlockPos pos)
    {
        if (_seen.Add(pos))
            _frontier.Enqueue(pos);
    }

    internal void Take(BlockPos pos)
    {
        if (Level.HasChunkAt(pos) && _seen.Add(pos))
            _contraption.AddBlock(Level, pos);
    }

    internal void Run()
    {
        while (_frontier.Count > 0)
            Visit(_frontier.Dequeue());
    }

    private void Visit(BlockPos pos)
    {
        if (Level.IsOutsideBuildHeight(pos))
            return;
        if (!Level.HasChunkAt(pos))
            throw AssemblyException.Unloaded(pos);
        if (_contraption.IsAnchor(pos))
            return;
        BlockState state = Level.GetBlockState(pos);
        BlockMovement movement = BlockMovement.Of(state);
        if (!movement.IsNecessary(Level, pos, state))
            return;
        if (!movement.IsAllowed(Level, pos, state))
            throw AssemblyException.Unmovable(pos, state.GetBlock().GetName());
        movement.AddLinked(this, pos, state);
        foreach (Direction side in Direction.Values)
            VisitNeighbour(pos, state, movement, side);
        _contraption.AddBlock(Level, pos);
        if (_contraption.Blocks.Count > MaxBlocks)
            throw new AssemblyException("structureTooLarge", MaxBlocks.ToString());
    }

    private void VisitNeighbour(BlockPos pos, BlockState state, BlockMovement movement, Direction side)
    {
        BlockPos next = pos.Relative(side);
        if (_contraption.IsAnchor(next) || !Level.HasChunkAt(next))
            return;
        BlockState nextState = Level.GetBlockState(next);
        BlockMovement nextMovement = BlockMovement.Of(nextState);
        if (!nextMovement.IsAllowed(Level, next, nextState))
        {
            if (side == _pushed && nextMovement.IsNecessary(Level, next, nextState))
                throw AssemblyException.Unmovable(next, nextState.GetBlock().GetName());
            return;
        }

        if (nextMovement.IsAttachedTowards(Level, next, nextState, side.GetOpposite()) ||
            _contraption.IsGlued(Level, pos, side) ||
            side == _pushed && !movement.IsNotSupportive(state, side) ||
            Sticks(state, movement, nextState, nextMovement, side))
            Add(next);
    }

    private static bool Sticks(BlockState state, BlockMovement movement, BlockState nextState,
        BlockMovement nextMovement, Direction side)
    {
        Block block = state.GetBlock();
        Block next = nextState.GetBlock();
        return CanStick(block, next) && !nextMovement.IsBrittle(nextState) &&
               block.GetPistonPushReaction(state) != PistonPushReaction.PushOnly &&
               next.GetPistonPushReaction(nextState) != PistonPushReaction.PushOnly &&
               !movement.IsNotSupportive(state, side) && !nextMovement.IsNotSupportive(nextState, side.GetOpposite());
    }

    private static bool CanStick(Block block, Block next)
    {
        if (block == Blocks.SlimeBlock)
            return next != Blocks.HoneyBlock;
        if (block == Blocks.HoneyBlock)
            return next != Blocks.SlimeBlock;
        return next == Blocks.SlimeBlock || next == Blocks.HoneyBlock;
    }
}
