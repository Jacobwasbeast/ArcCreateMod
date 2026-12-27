using System;
using ArcCreate.Logistics.Funnels;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Belts;

internal static class BeltFunnels
{
    private const float Middle = 0.5f;
    private const float ExtendedReach = 0.499f;

    internal static bool Meet(BeltBlockEntity belt, BeltItem item, float next, bool forward)
    {
        Level level = belt.Level;
        Direction movement = belt.MovementFacing;
        int step = forward ? 1 : -1;
        for (int segment = Math.Clamp((int)Math.Floor(item.Position), 0, belt.Length - 1);
             segment >= 0 && segment < belt.Length && (forward ? segment <= next : segment + 1 >= next);
             segment += step)
        {
            BlockPos pos = belt.GetSegmentPos(segment).Above();
            BlockState state = level.GetBlockState(pos);
            if (state.GetBlock() is not BeltFunnelBlock block)
                continue;
            Direction facing = block.FacingOf(state);
            FunnelShape shape = BeltFunnelBlock.ShapeOf(state);
            if (facing == movement || shape == FunnelShape.Pushing)
                continue;
            float entry = segment + Middle - (shape == FunnelShape.Extended ? step * ExtendedReach : 0.0f);
            if (forward ? next <= entry : next >= entry)
                return false;
            bool blocks = facing == movement.GetOpposite();
            if (blocks)
                item.StopAt(entry);
            if (!level.IsClientSide && !item.Stack.IsEmpty() &&
                level.GetBlockEntity(pos) is FunnelBlockEntity funnel && funnel.InsertFromBelt(item.Stack))
                belt.MarkItemsChanged();
            if (blocks)
                return true;
        }

        return false;
    }

    internal static FunnelBlockEntity FindTaker(Level level, BlockPos pos, Direction facing)
    {
        BlockState state = level.GetBlockState(pos);
        return state.GetBlock() is BeltFunnelBlock block && BeltFunnelBlock.ShapeOf(state) == FunnelShape.Pulling &&
               (facing == null || block.FacingOf(state) == facing)
            ? level.GetBlockEntity(pos) as FunnelBlockEntity
            : null;
    }

    internal static bool IsBlocked(Level level, BlockPos pos)
    {
        return BaseFunnelBlock.FindFacing(level.GetBlockState(pos)) == null && Kinetics.Collision.Exists(level, pos);
    }
}
