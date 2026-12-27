using System;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Logistics;

internal static class ContainerSlots
{
    internal static int Insert(IWorldlyContainer container, ItemInstance stack, Direction side, bool simulate)
    {
        int left = stack.GetCount();
        int limit = Math.Min(container.GetMaxStackSize(), stack.GetMaxStackSize());
        foreach (int slot in container.GetSlotsForFace(side))
        {
            if (left == 0)
                break;
            ItemInstance current = container.GetItem((uint)slot);
            int moved = Math.Min(left, limit - current.GetCount());
            if (moved <= 0 || !current.IsEmpty() && !HopperBlockEntity.CanMergeItems(current, stack) ||
                !HopperBlockEntity.CanPlaceItemInContainer(container, stack, slot, side))
                continue;
            left -= moved;
            if (simulate)
                continue;
            ItemInstance next = stack.Copy();
            next.SetCount(current.GetCount() + moved);
            container.SetItem((uint)slot, next);
            container.SetChanged();
        }

        return stack.GetCount() - left;
    }

    internal static ItemInstance Take(IWorldlyContainer container, Direction side,
        Func<ItemInstance, int> countWanted, bool simulate)
    {
        foreach (int slot in container.GetSlotsForFace(side))
        {
            ItemInstance stack = container.GetItem((uint)slot);
            if (stack.IsEmpty() || !HopperBlockEntity.CanTakeItemFromContainer(container, stack, slot, side))
                continue;
            int wanted = Math.Min(countWanted(stack), stack.GetCount());
            if (wanted <= 0)
                continue;
            if (simulate)
                return stack;
            ItemInstance taken = container.RemoveItem((uint)slot, wanted);
            container.SetChanged();
            return taken;
        }

        return ItemInstance.Empty;
    }
}
