using System;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration;

internal static class PlacementAssist
{
    internal const int Range = 12;

    internal static bool Place(Player player, Level level, InteractionHand hand, BlockPos last, Direction direction)
    {
        ItemInstance held = player.GetItemInHand(hand);
        int count = held.GetCount();
        InteractionResult result = held.GetItem()
            .UseOn(player, level, last, hand, direction, 0.5f, 0.5f, 0.5f, false);
        if (player.Abilities.Instabuild)
            held.SetCount(count);
        return result == InteractionResult.Success;
    }

    internal static Direction FindFree(Level level, BlockPos pos, DirectionAxis skipped, float hitX, float hitY,
        float hitZ)
    {
        foreach (Direction side in SortByDistance(hitX, hitY, hitZ))
            if (side.Axis != skipped && level.GetBlockState(pos.Relative(side)).GetMaterial().IsReplaceable())
                return side;
        return null;
    }

    internal static Direction[] SortByDistance(float hitX, float hitY, float hitZ)
    {
        var directions = Direction.Values.ToArray();
        Array.Sort(directions, (first, second) => Measure(second).CompareTo(Measure(first)));
        return directions;

        float Measure(Direction direction)
        {
            return (hitX - 0.5f) * direction.StepX + (hitY - 0.5f) * direction.StepY +
                   (hitZ - 0.5f) * direction.StepZ;
        }
    }
}
