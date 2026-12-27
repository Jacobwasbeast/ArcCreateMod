using System;
using System.Collections.Generic;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Fluids.Pipes;

internal sealed class PressureMap
{
    private readonly Level _level;
    private readonly BlockPos _pump;
    private readonly bool _pulls;
    private readonly Dictionary<BlockPos, PressureNode> _nodes = new();

    internal PressureMap(Level level, BlockPos pump, Direction side, bool pulls)
    {
        _level = level;
        _pump = pump;
        _pulls = pulls;
        if (HasReachedEnd(pump, side))
            return;
        BlockPos first = pump.Relative(side);
        Direction back = side.GetOpposite();
        NodeAt(first, 1).Add(back, !pulls);
        Explore(first, back);
        Search(_nodes[first], back);
    }

    internal void Apply(float pressure)
    {
        var used = new int[FluidSettings.PumpRange.Value + 1];
        foreach (PressureNode node in _nodes.Values)
            used[node.Distance] += node.UsedSides;
        foreach (PressureNode node in _nodes.Values)
        {
            if (node.UsedSides == 0 || PipeSearch.Find(_level, node.Pos) is not { } pipe)
                continue;
            float share = pressure / Math.Max(1, used[node.Distance] - 1);
            foreach (Direction side in Direction.Values)
                if (node.Uses(side))
                    pipe.AddPressure(side, node.Pulls(side), share);
        }
    }

    private void Explore(BlockPos first, Direction entry)
    {
        var frontier = new Queue<BlockPos>();
        var visited = new HashSet<BlockPos>();
        frontier.Enqueue(first);
        while (frontier.Count > 0)
        {
            BlockPos pos = frontier.Dequeue();
            if (!visited.Add(pos) || PipeSearch.Find(_level, pos) == null)
                continue;
            BlockState state = _level.GetBlockState(pos);
            PressureNode node = _nodes[pos];
            foreach (Direction side in Direction.Values)
            {
                if (!PipeSearch.IsOpenAt(state, side) || pos.Equals(first) && side == entry)
                    continue;
                BlockPos next = pos.Relative(side);
                if (!_level.HasChunkAt(next))
                    continue;
                if (HasReachedEnd(pos, side))
                {
                    node.AddTarget(side, _pulls);
                    continue;
                }

                Direction back = side.GetOpposite();
                if (visited.Contains(next) || next.Equals(_pump) ||
                    !PipeSearch.IsOpenAt(_level.GetBlockState(next), back) ||
                    _level.GetBlockEntity(next) is PumpBlockEntity)
                    continue;
                if (node.Distance + 1 >= FluidSettings.PumpRange.Value)
                {
                    node.AddTarget(side, _pulls);
                    continue;
                }

                node.Add(side, _pulls);
                NodeAt(next, node.Distance + 1).Add(back, !_pulls);
                frontier.Enqueue(next);
            }
        }
    }

    private bool Search(PressureNode node, Direction entry)
    {
        if (!node.LeadsSomewhere.HasValue)
        {
            node.LeadsSomewhere = false;
            foreach (Direction side in Direction.Values)
            {
                bool isTarget = node.IsTarget(side);
                if (!isTarget && (!node.Continues(side, _pulls) ||
                                  !Search(_nodes[node.Pos.Relative(side)], side.GetOpposite())))
                    continue;
                node.Use(side);
                node.LeadsSomewhere = true;
            }
        }

        if (node.LeadsSomewhere == true)
            node.Use(entry);
        return node.LeadsSomewhere.Value;
    }

    private bool HasReachedEnd(BlockPos pos, Direction side)
    {
        BlockPos next = pos.Relative(side);
        Direction back = side.GetOpposite();
        if (PipeSearch.IsOpenAt(_level.GetBlockState(next), back))
            return _level.GetBlockEntity(next) is PumpBlockEntity pump && pump.PullsOn(back) != _pulls;
        return PipeSearch.HasStorage(_level, next, back) || PipeSearch.IsOpenEnd(_level, pos, side);
    }

    private PressureNode NodeAt(BlockPos pos, int distance)
    {
        if (!_nodes.TryGetValue(pos, out PressureNode node))
        {
            node = new PressureNode(pos, distance);
            _nodes.Add(pos, node);
        }

        return node;
    }
}
