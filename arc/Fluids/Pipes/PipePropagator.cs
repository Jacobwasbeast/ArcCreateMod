using System.Collections.Generic;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Fluids.Pipes;

internal static class PipePropagator
{
    private const int UpdateDelay = 1;

    internal static void Schedule(Level level, BlockPos pos, Block block)
    {
        if (!level.IsClientSide)
            level.AddToTickNextTick(pos, block, UpdateDelay);
    }

    internal static void OnNeighborChanged(Level level, BlockPos pos, BlockState state, BlockPos from)
    {
        Block changed = level.GetBlockState(from).GetBlock();
        if (changed is IPipeBlock or LiquidBlock)
            return;
        foreach (Direction side in Direction.Values)
            if (pos.Relative(side).Equals(from) && PipeSearch.IsOpenAt(state, side))
                Schedule(level, pos, state.GetBlock());
    }

    internal static void Rebuild(Level level, BlockPos start, BlockState startState = null)
    {
        var frontier = new Queue<(BlockPos Pos, int Distance)>();
        var visited = new HashSet<BlockPos>();
        var pumps = new List<(PumpBlockEntity Pump, Direction Side)>();
        frontier.Enqueue((start, 0));
        while (frontier.Count > 0)
        {
            (BlockPos pos, int distance) = frontier.Dequeue();
            if (!visited.Add(pos) || PipeSearch.Find(level, pos) is not { } pipe)
                continue;
            BlockState state = pos.Equals(start) && startState != null ? startState : level.GetBlockState(pos);
            pipe.Reset();
            foreach (Direction side in Direction.Values)
            {
                if (!PipeSearch.IsOpenAt(state, side))
                    continue;
                BlockPos next = pos.Relative(side);
                Direction back = side.GetOpposite();
                if (visited.Contains(next) || PipeSearch.Find(level, next) is not { } beyond ||
                    !PipeSearch.IsOpenAt(level.GetBlockState(next), back))
                    continue;
                if (level.GetBlockEntity(next) is PumpBlockEntity pump)
                    pumps.Add((pump, back));
                else if (distance < FluidSettings.PumpRange.Value || beyond.HasPressure)
                    frontier.Enqueue((next, distance + 1));
            }
        }

        foreach ((PumpBlockEntity pump, Direction side) in pumps)
            pump.ScheduleSide(side);
    }

    internal static void ResetNetworks(PipeFlow start, Direction startSide)
    {
        var frontier = new Queue<PipeFlow>();
        var visited = new HashSet<PipeFlow>();
        frontier.Enqueue(start);
        while (frontier.Count > 0)
        {
            PipeFlow pipe = frontier.Dequeue();
            if (!visited.Add(pipe))
                continue;
            foreach (Direction side in Direction.Values)
            {
                if (pipe == start && side != startSide)
                    continue;
                if (pipe.At(side) is not { Stream.IsInbound: true } connection)
                    continue;
                connection.ResetNetwork();
                if (PipeSearch.Find(pipe.Level, pipe.Pos.Relative(side)) is { } next)
                    frontier.Enqueue(next);
            }
        }
    }
}
