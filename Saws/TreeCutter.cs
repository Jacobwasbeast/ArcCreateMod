using System;
using System.Collections.Generic;
using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Saws;

internal sealed class TreeCutter
{
    private const int RedCapReach = 2;
    private const int CapReach = 3;
    private const int NoReach = -1;

    private static readonly Tag<Block> s_attachments =
        TagRegistry.Block(new Identifier(CreateMod.Id, "tree_attachments"));

    private static readonly Tag<Block> s_wart = TagRegistry.Block(new Identifier("minecraft", "wart_blocks"));

    private readonly Level _level;
    private readonly BlockPos _cut;
    private readonly Tree _tree = new();
    private readonly HashSet<BlockPos> _visited = new();
    private readonly Queue<BlockPos> _frontier = new();

    private TreeCutter(Level level, BlockPos cut)
    {
        _level = level;
        _cut = cut;
    }

    internal static Tree Find(Level level, BlockPos cut, BlockState broken)
    {
        var cutter = new TreeCutter(level, cut);
        if (SawRules.IsTallPlant(broken))
            cutter.FindStalk();
        else if (SawRules.IsChorus(broken))
            cutter.FindChorus();
        else if (cutter.IsCutThrough())
            cutter.FindTree();
        return cutter._tree;
    }

    private void FindStalk()
    {
        for (BlockPos pos = _cut.Above(); SawRules.IsTallPlant(_level.GetBlockState(pos)); pos = pos.Above())
            _tree.Logs.Add(pos);
        _tree.Logs.Reverse();
    }

    private void FindChorus()
    {
        VisitChorus(_cut.Above());
        while (_frontier.TryDequeue(out BlockPos pos))
        {
            _tree.Logs.Add(pos);
            foreach (Direction side in Direction.Values)
                VisitChorus(pos.Relative(side));
        }

        _tree.Logs.Reverse();
    }

    private void VisitChorus(BlockPos pos)
    {
        if (SawRules.IsChorus(_level.GetBlockState(pos)) && _visited.Add(pos))
            _frontier.Enqueue(pos);
    }

    private bool IsCutThrough()
    {
        var visited = new HashSet<BlockPos>();
        var frontier = new Queue<BlockPos>();
        frontier.Enqueue(_cut);
        frontier.Enqueue(_cut.Above());
        while (frontier.TryDequeue(out BlockPos pos))
        {
            if (!visited.Add(pos) || !SawRules.IsLog(_level.GetBlockState(pos)))
                continue;
            bool isLowest = pos.Y == _cut.Y;
            if (!isLowest && !_cut.Equals(pos.Below()) && SawRules.IsLog(_level.GetBlockState(pos.Below())))
                return false;
            foreach (Direction side in Direction.Values)
                if (side != Direction.Down && (side != Direction.UP || isLowest))
                    frontier.Enqueue(pos.Relative(side));
        }

        return true;
    }

    private void FindTree()
    {
        _visited.Add(_cut);
        AddAround(_cut, 0);
        while (_frontier.TryDequeue(out BlockPos pos))
        {
            if (!_visited.Add(pos) || !SawRules.IsLog(_level.GetBlockState(pos)))
                continue;
            _tree.Logs.Add(pos);
            AddAround(pos, 0);
        }

        _visited.Clear();
        foreach (BlockPos log in _tree.Logs)
        {
            _visited.Add(log);
            _frontier.Enqueue(log);
        }

        FindLeaves(LeafDistances.Measure(_level, _tree.Logs));
    }

    private void AddAround(BlockPos pos, int lowest)
    {
        for (int x = -1; x <= 1; x++)
        for (int y = lowest; y <= 1; y++)
        for (int z = -1; z <= 1; z++)
        {
            BlockPos next = pos.Offset(x, y, z);
            if (!_visited.Contains(next))
                _frontier.Enqueue(next);
        }
    }

    private void FindLeaves(LeafDistances distances)
    {
        while (_frontier.TryDequeue(out BlockPos from))
        {
            int distance = SawRules.IsLeaf(_level.GetBlockState(from)) ? distances.Get(from) : 0;
            for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
            for (int z = -1; z <= 1; z++)
            {
                BlockPos pos = from.Offset(x, y, z);
                if (!_visited.Contains(pos))
                    VisitLeaf(pos, distance, distances);
            }
        }
    }

    private void VisitLeaf(BlockPos pos, int distance, LeafDistances distances)
    {
        BlockState state = _level.GetBlockState(pos);
        if (s_attachments.Contains(state.GetBlock()))
        {
            _tree.Attachments.Add(pos);
            _visited.Add(pos);
            return;
        }

        int reach = Math.Max(Math.Abs(pos.X - _cut.X), Math.Abs(pos.Z - _cut.Z));
        if (reach > GetCapReach(state.GetBlock()) && (!SawRules.IsLeaf(state) || distances.Get(pos) <= distance))
            return;
        _visited.Add(pos);
        _tree.Leaves.Add(pos);
        _frontier.Enqueue(pos);
    }

    private static int GetCapReach(Block block)
    {
        if (block == Blocks.RedMushroomBlock)
            return RedCapReach;
        return block == Blocks.BrownMushroomBlock || block == Blocks.WeepingVines ||
               block == Blocks.WeepingVinesPlant || s_wart.Contains(block)
            ? CapReach
            : NoReach;
    }
}
