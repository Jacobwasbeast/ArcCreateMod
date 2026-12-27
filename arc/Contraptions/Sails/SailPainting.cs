using System.Collections.Generic;
using ArcCreate.Kinetics;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Sails;

internal static class SailPainting
{
    private const int MostPainted = 100;

    internal static void Paint(Level level, BlockPos pos, BlockState state, SailBlock look,
        (float X, float Y, float Z) hit)
    {
        BlockState painted = look.DefaultBlockState.SetValue(TurnableBlock.Facing, TurnableBlock.FacingOf(state));
        if (state != painted)
        {
            level.SetBlockAndUpdate(pos, painted);
            return;
        }

        Direction facing = TurnableBlock.FacingOf(state);
        Direction beside = AlignedPlacement.FindSide(facing.Axis, hit, side =>
            IsSail(level.GetBlockState(pos.Relative(side)), facing, false) &&
            level.GetBlockState(pos.Relative(side)) != painted);
        if (beside != null)
            level.SetBlockAndUpdate(pos.Relative(beside), painted);
        else
            PaintAll(level, pos, facing, painted, look.IsFrame);
    }

    private static void PaintAll(Level level, BlockPos start, Direction facing, BlockState painted,
        bool includesFrames)
    {
        var frontier = new Queue<BlockPos>();
        var visited = new HashSet<BlockPos> { start };
        frontier.Enqueue(start);
        for (int i = 0; i < MostPainted && frontier.Count > 0; i++)
        {
            BlockPos pos = frontier.Dequeue();
            foreach (Direction side in Direction.Values)
            {
                BlockPos next = pos.Relative(side);
                if (side.Axis == facing.Axis || !IsSail(level.GetBlockState(next), facing, includesFrames) ||
                    !visited.Add(next))
                    continue;
                if (level.GetBlockState(next) != painted)
                    level.SetBlockAndUpdate(next, painted);
                frontier.Enqueue(next);
            }
        }
    }

    private static bool IsSail(BlockState state, Direction facing, bool includesFrames)
    {
        return state.GetBlock() is SailBlock sail && (includesFrames || !sail.IsFrame) &&
               TurnableBlock.FacingOf(state) == facing;
    }
}
