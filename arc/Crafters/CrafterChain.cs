using System.Collections.Generic;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Crafters;

internal static class CrafterChain
{
    private static readonly List<CrafterBlockEntity> s_found = new();
    private static readonly List<CrafterBlockEntity> s_reachedFrom = new();
    private static readonly HashSet<CrafterBlockEntity> s_seen = new();

    internal static List<CrafterBlockEntity> Collect(CrafterBlockEntity root)
    {
        s_found.Clear();
        s_reachedFrom.Clear();
        s_seen.Clear();
        s_found.Add(root);
        s_reachedFrom.Add(null);
        for (int i = 0; i < s_found.Count; i++)
        {
            CrafterBlockEntity crafter = s_found[i];
            if (!s_seen.Add(crafter))
                return null;
            CrafterBlockEntity from = s_reachedFrom[i];
            if (FindTarget(crafter) is { } target && target != from)
                Reach(target, crafter);
            foreach (Direction side in Direction.Values)
                if (FindFeeder(crafter, side) is { } feeder && feeder != from)
                    Reach(feeder, crafter);
        }

        return s_found;
    }

    internal static CrafterBlockEntity FindTarget(CrafterBlockEntity crafter)
    {
        BlockState state = crafter.Layout;
        return Find(crafter.Level, crafter.Pos.Relative(CrafterBlock.TargetOf(state)),
            HorizontalKineticBlock.FacingOf(state));
    }

    internal static bool HasFeeders(CrafterBlockEntity crafter)
    {
        foreach (Direction side in Direction.Values)
            if (FindFeeder(crafter, side) != null)
                return true;
        return false;
    }

    internal static bool HaveAllFeedersFinished(CrafterBlockEntity crafter)
    {
        foreach (Direction side in Direction.Values)
            if (FindFeeder(crafter, side) is { Phase: not CrafterPhase.Waiting })
                return false;
        return true;
    }

    private static void Reach(CrafterBlockEntity crafter, CrafterBlockEntity from)
    {
        s_found.Add(crafter);
        s_reachedFrom.Add(from);
    }

    private static CrafterBlockEntity FindFeeder(CrafterBlockEntity crafter, Direction side)
    {
        BlockState state = crafter.Layout;
        Direction facing = HorizontalKineticBlock.FacingOf(state);
        if (side.Axis == facing.Axis || side == CrafterBlock.TargetOf(state))
            return null;
        CrafterBlockEntity feeder = Find(crafter.Level, crafter.Pos.Relative(side), facing);
        return feeder != null && CrafterBlock.TargetOf(feeder.Layout) == side.GetOpposite() ? feeder : null;
    }

    private static CrafterBlockEntity Find(LevelSource level, BlockPos pos, Direction facing)
    {
        BlockState state = level.GetBlockState(pos);
        return state.GetBlock() is CrafterBlock && HorizontalKineticBlock.FacingOf(state) == facing
            ? level.GetBlockEntity(pos) as CrafterBlockEntity
            : null;
    }
}
