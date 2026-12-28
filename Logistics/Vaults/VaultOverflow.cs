using System.Collections.Generic;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;
using ConsolesForever.Util;

namespace ArcCreate.Logistics.Vaults;

internal static class VaultOverflow
{
    private const string ItemsTag = "Items";
    private const string SlotTag = "Slot";
    private const string OverflowTag = "Overflow";

    internal static List<ItemInstance> Load(CompoundTag tag, NonNullList<ItemInstance> items)
    {
        ContainerHelper.LoadAllItems(tag, items);
        var overflow = new List<ItemInstance>();
        ListTag stored = tag.GetList(ItemsTag, Tag.TagCompound);
        for (int i = 0; i < stored.Size(); i++)
            if (stored.GetCompound(i).GetByte(SlotTag) >= items.Size())
                overflow.Add(new ItemInstance(stored.GetCompound(i)));
        ListTag waiting = tag.GetList(OverflowTag, Tag.TagCompound);
        for (int i = 0; i < waiting.Size(); i++)
            overflow.Add(new ItemInstance(waiting.GetCompound(i)));
        return overflow;
    }

    internal static void Save(CompoundTag tag, List<ItemInstance> overflow)
    {
        if (overflow.Count == 0)
        {
            tag.Remove(OverflowTag);
            return;
        }

        var waiting = new ListTag();
        foreach (ItemInstance stack in overflow)
        {
            var saved = new CompoundTag();
            stack.Save(saved);
            waiting.Add(saved);
        }

        tag.Put(OverflowTag, waiting);
    }

    internal static bool Refill(NonNullList<ItemInstance> items, List<ItemInstance> overflow)
    {
        bool isRefilled = false;
        for (uint slot = 0; slot < items.Size() && overflow.Count > 0; slot++)
        {
            if (!items.OpIndex(slot).IsEmpty())
                continue;
            items.Set(slot, overflow[^1]);
            overflow.RemoveAt(overflow.Count - 1);
            isRefilled = true;
        }

        return isRefilled;
    }
}
