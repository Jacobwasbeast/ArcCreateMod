using System;
using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcCreate.ChainConveyors;

internal static class ChainSupply
{
    internal static bool IsChain(ItemInstance stack) => stack.GetItem() == Item.ByBlock(Blocks.Chain);

    internal static bool Has(Player player, int count)
    {
        if (player.Abilities.Instabuild)
            return true;
        int found = Count(player.Inventory.Offhand.Items);
        return found + Count(player.Inventory.Items.Items) >= count;
    }

    internal static void Take(Player player, int count)
    {
        if (player.Abilities.Instabuild)
            return;
        Inventory inventory = player.Inventory;
        for (int slot = 0; slot < inventory.Items.Items.Length; slot++)
            if (slot != inventory.Selected)
                TakeFrom(inventory.Items.Items, slot, ref count);
        TakeFrom(inventory.Items.Items, inventory.Selected, ref count);
        TakeFrom(inventory.Offhand.Items, 0, ref count);
    }

    internal static void Return(Player player, int count)
    {
        if (player.Abilities.Instabuild)
            return;
        foreach (ItemInstance stack in Split(count))
            player.Inventory.PlaceItemBackInInventory(player.Level, stack);
    }

    internal static List<ItemInstance> Split(int count)
    {
        var stacks = new List<ItemInstance>();
        Item chain = Item.ByBlock(Blocks.Chain);
        int most = new ItemInstance(chain).GetMaxStackSize();
        for (; count > 0; count -= most)
            stacks.Add(new ItemInstance(chain, Math.Min(count, most)));
        return stacks;
    }

    private static int Count(ItemInstance[] stacks)
    {
        int found = 0;
        foreach (ItemInstance stack in stacks)
            if (IsChain(stack))
                found += stack.GetCount();
        return found;
    }

    private static void TakeFrom(ItemInstance[] stacks, int slot, ref int count)
    {
        ItemInstance stack = stacks[slot];
        if (count == 0 || !IsChain(stack))
            return;
        int taken = Math.Min(count, stack.GetCount());
        count -= taken;
        stack.Shrink(taken);
        if (stack.GetCount() == 0)
            stacks[slot] = ItemInstance.Empty;
    }
}
