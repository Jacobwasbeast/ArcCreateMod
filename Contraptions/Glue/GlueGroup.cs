using System.Collections.Generic;
using ArcCreate.Contraptions.Movement;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Glue;

internal sealed class GlueGroup
{
    private const int MostBlocks = 4096;

    private readonly Level _level;
    private readonly BoundingBox _area;
    private readonly GlueLookup _glue;
    private readonly HashSet<BlockPos> _blocks = new();

    private GlueGroup(Level level, BlockPos from, BlockPos to, bool followsGlue)
    {
        _level = level;
        _area = BoundingBox.CreateProper(from.X, from.Y, from.Z, to.X, to.Y, to.Z);
        _glue = followsGlue ? new GlueLookup(level) : null;
    }

    internal static HashSet<BlockPos> Find(Level level, BlockPos from, BlockPos to, bool followsGlue)
    {
        var group = new GlueGroup(level, from, to, followsGlue);
        group.Spread(from);
        return group._blocks.Count < 2 && group._blocks.Contains(to) ? null : group._blocks;
    }

    private void Spread(BlockPos from)
    {
        var frontier = new Queue<BlockPos>();
        frontier.Enqueue(from);
        _blocks.Add(from);
        while (frontier.Count > 0 && _blocks.Count < MostBlocks)
        {
            BlockPos pos = frontier.Dequeue();
            foreach (Direction side in Direction.Values)
            {
                BlockPos next = pos.Relative(side);
                if (!_blocks.Contains(next) && IsJoined(pos, side, next) && _blocks.Add(next))
                    frontier.Enqueue(next);
            }
        }
    }

    private bool IsJoined(BlockPos pos, Direction side, BlockPos next)
    {
        BlockState state = _level.GetBlockState(pos);
        BlockState other = _level.GetBlockState(next);
        BlockMovement movement = BlockMovement.Of(state);
        BlockMovement otherMovement = BlockMovement.Of(other);
        Direction back = side.GetOpposite();
        if (!_area.IsInside(next) && !otherMovement.IsSticky(other, back) &&
            !(_glue != null && (movement.IsSticky(state, side) || _glue.Joins(pos, side))))
            return false;
        return otherMovement.IsNecessary(_level, next, other) && movement.CanGlue(_level, pos, state, side) &&
               otherMovement.CanGlue(_level, next, other, back);
    }
}
