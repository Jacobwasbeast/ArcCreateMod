using System;
using System.Collections.Generic;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Crafters;

internal static class CrafterChain
{
    [ThreadStatic] private static List<CrafterBlockEntity> t_found;
    [ThreadStatic] private static List<CrafterBlockEntity> t_reachedFrom;
    [ThreadStatic] private static HashSet<CrafterBlockEntity> t_seen;

    internal static List<CrafterBlockEntity> Collect(CrafterBlockEntity root)
    {
        (t_found ??= new List<CrafterBlockEntity>()).Clear();
        (t_reachedFrom ??= new List<CrafterBlockEntity>()).Clear();
        (t_seen ??= new HashSet<CrafterBlockEntity>()).Clear();
        t_found.Add(root);
        t_reachedFrom.Add(null);
        for (int i = 0; i < t_found.Count; i++)
        {
            CrafterBlockEntity crafter = t_found[i];
            if (!t_seen.Add(crafter))
                return null;
            CrafterBlockEntity from = t_reachedFrom[i];
            if (FindTarget(crafter) is { } target && target != from)
                Reach(target, crafter);
            foreach (Direction side in Direction.Values)
                if (FindFeeder(crafter, side) is { } feeder && feeder != from)
                    Reach(feeder, crafter);
        }

        return t_found;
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
        t_found.Add(crafter);
        t_reachedFrom.Add(from);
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
