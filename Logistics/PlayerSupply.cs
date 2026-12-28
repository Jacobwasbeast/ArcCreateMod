using System;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcCreate.Logistics;

internal static class PlayerSupply
{
    internal static bool Has(Player player, Item item, int count)
    {
        return player.Abilities.Instabuild ||
               Count(player.Inventory.Items.Items, item) + Count(player.Inventory.Offhand.Items, item) >= count;
    }

    internal static void Take(Player player, Item item, int count)
    {
        if (player.Abilities.Instabuild)
            return;
        Inventory inventory = player.Inventory;
        for (int slot = 0; slot < inventory.Items.Items.Length; slot++)
            if (slot != inventory.Selected)
                TakeFrom(inventory.Items.Items, slot, item, ref count);
        TakeFrom(inventory.Items.Items, (int)inventory.Selected, item, ref count);
        TakeFrom(inventory.Offhand.Items, 0, item, ref count);
    }

    internal static void Give(Player player, Item item, int count)
    {
        int most = new ItemInstance(item).GetMaxStackSize();
        for (; count > 0; count -= most)
            player.Inventory.PlaceItemBackInInventory(player.Level, new ItemInstance(item, Math.Min(count, most)));
    }

    private static int Count(ItemInstance[] stacks, Item item)
    {
        int found = 0;
        foreach (ItemInstance stack in stacks)
            if (!stack.IsEmpty() && stack.GetItem() == item)
                found += stack.GetCount();
        return found;
    }

    private static void TakeFrom(ItemInstance[] stacks, int slot, Item item, ref int count)
    {
        ItemInstance stack = stacks[slot];
        if (count == 0 || stack.IsEmpty() || stack.GetItem() != item)
            return;
        int taken = Math.Min(count, stack.GetCount());
        count -= taken;
        stack.Shrink(taken);
        if (stack.GetCount() == 0)
            stacks[slot] = ItemInstance.Empty;
    }
}
