using System;
using Arc.Api.Networking;
using Arc.Api.Util;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Server.Players;

namespace ArcCreate.Equipment.Toolboxes;

internal static class ToolboxChannel
{
    private const int StoredSlots = 36;

    internal static Identifier Equip { get; } = new(CreateMod.Id, "toolbox_equip");
    internal static Identifier Unequip { get; } = new(CreateMod.Id, "toolbox_unequip");
    internal static Identifier Deposit { get; } = new(CreateMod.Id, "toolbox_dispose_all");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Equip, (server, player, handler, buffer, sender) =>
            LinkSlot(player, Find(player, buffer.ReadBlockPos()), buffer.ReadVarInt(), buffer.ReadVarInt()));
        ServerPlayNetworking.RegisterGlobalReceiver(Unequip, (server, player, handler, buffer, sender) =>
            Toolbelts.Unlink(player, buffer.ReadVarInt(), false));
        ServerPlayNetworking.RegisterGlobalReceiver(Deposit, (server, player, handler, buffer, sender) =>
            DepositAll(player, Find(player, buffer.ReadBlockPos())));
    }

    internal static PacketByteBuf WriteEquip(BlockPos toolbox, int compartment, int hotbarSlot)
    {
        return PacketByteBufs.Create().WriteBlockPos(toolbox).WriteVarInt(compartment).WriteVarInt(hotbarSlot);
    }

    internal static PacketByteBuf WriteUnequip(int hotbarSlot) => PacketByteBufs.Create().WriteVarInt(hotbarSlot);

    internal static PacketByteBuf WriteDeposit(BlockPos toolbox) => PacketByteBufs.Create().WriteBlockPos(toolbox);

    private static ToolboxBlockEntity Find(ServerPlayer player, BlockPos pos)
    {
        return !player.IsSpectator() && player.Level.HasChunkAt(pos) && Toolbelts.IsNear(player, pos)
            ? player.Level.GetBlockEntity(pos) as ToolboxBlockEntity
            : null;
    }

    private static void LinkSlot(Player player, ToolboxBlockEntity toolbox, int compartment, int hotbarSlot)
    {
        if (toolbox == null || hotbarSlot < 0 || hotbarSlot >= Toolbelt.Slots ||
            compartment < 0 || compartment >= ToolboxInventory.Compartments)
            return;
        Toolbelts.Unlink(player, hotbarSlot, false);
        ItemInstance held = player.Inventory.GetItem((uint)hotbarSlot);
        if (!held.IsEmpty() && !ToolboxInventory.CanShare(held, toolbox.Inventory.GetFilter(compartment)))
            PutAway(player, toolbox, hotbarSlot, held);
        toolbox.Connect(player, compartment, hotbarSlot);
        Toolbelts.Link(player, hotbarSlot, new ToolbeltLink(toolbox.Pos, compartment));
    }

    private static void PutAway(Player player, ToolboxBlockEntity toolbox, int hotbarSlot, ItemInstance held)
    {
        ItemInstance left = held.Copy();
        left.Shrink(toolbox.Inventory.Deposit(left));
        if (!left.IsEmpty())
            MoveToBackpack(player, left);
        if (left.GetCount() != held.GetCount())
            player.Inventory.SetItem((uint)hotbarSlot, left.IsEmpty() ? ItemInstance.Empty : left);
    }

    private static void MoveToBackpack(Player player, ItemInstance stack)
    {
        for (int slot = Toolbelt.Slots; slot < StoredSlots && !stack.IsEmpty(); slot++)
        {
            ItemInstance current = player.Inventory.GetItem((uint)slot);
            if (!current.IsEmpty() && SimpleContainer.IsSameItem(current, stack))
                Pour(player, slot, current, stack);
        }

        for (int slot = Toolbelt.Slots; slot < StoredSlots && !stack.IsEmpty(); slot++)
            if (player.Inventory.GetItem((uint)slot).IsEmpty())
                Pour(player, slot, ItemInstance.Empty, stack);
    }

    private static void Pour(Player player, int slot, ItemInstance current, ItemInstance stack)
    {
        int moved = Math.Min(stack.GetCount(), stack.GetMaxStackSize() - current.GetCount());
        if (moved <= 0)
            return;
        ItemInstance filled = stack.Copy();
        filled.SetCount(current.GetCount() + moved);
        player.Inventory.SetItem((uint)slot, filled);
        stack.Shrink(moved);
    }

    private static void DepositAll(Player player, ToolboxBlockEntity toolbox)
    {
        if (toolbox == null)
            return;
        for (int slot = 0; slot < StoredSlots; slot++)
        {
            if (Toolbelts.FindLink(player, slot)?.Pos == toolbox.Pos)
                Toolbelts.Unlink(player, slot, true);
            ItemInstance held = player.Inventory.GetItem((uint)slot);
            int deposited = toolbox.Inventory.Deposit(held);
            if (deposited == 0)
                continue;
            ItemInstance left = held.Copy();
            left.Shrink(deposited);
            player.Inventory.SetItem((uint)slot, left.IsEmpty() ? ItemInstance.Empty : left);
        }
    }
}
