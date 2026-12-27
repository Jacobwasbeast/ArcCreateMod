using ArcCreate.Logistics.Filters;
using ArcCreate.Notices;
using ArcCreate.Settings;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Equipment.Clipboards.Copying;

internal sealed class FilterCopy : CopiedSetting
{
    private const string FilterTag = "Filter";
    private const string MissingKey = "create.logistics.filter.requires_item_in_inventory";

    internal override bool IsOn(BlockEntity entity, Direction side) => FindFilter(entity, side) != null;

    internal override void Copy(BlockEntity entity, Direction side, CompoundTag values)
    {
        ItemInstance filter = FindFilter(entity, side).Item;
        var tag = new CompoundTag();
        if (!filter.IsEmpty())
            filter.Save(tag);
        Open(values, CopyKeys.Filter).Put(FilterTag, tag);
    }

    internal override bool CanPaste(CompoundTag values, BlockEntity entity, Direction side)
    {
        return Has(values, CopyKeys.Filter, FilterTag);
    }

    internal override bool Paste(CompoundTag values, BlockEntity entity, Direction side, Player player)
    {
        CompoundTag tag = values.GetCompound(CopyKeys.Filter).GetCompound(FilterTag);
        ItemInstance copied = tag.IsEmpty() ? ItemInstance.Empty : new ItemInstance(tag);
        var filtered = (IFiltered)entity;
        if (filtered is ISelectiveFilter selective && !selective.AllowsFilter(copied))
            return false;
        ItemInstance replaced = filtered.FindFilter(side).Item;
        if (!player.IsCreative() && !Pay(player, copied, replaced))
        {
            PlayerNotice.Tell(player, MissingKey, copied);
            EquipmentSounds.Deny(player.Level, new BlockPos(player));
            return false;
        }

        BlockFilters.Set(entity, filtered, side, copied);
        return true;
    }

    private static ItemFilter FindFilter(BlockEntity entity, Direction side)
    {
        return entity is IFiltered filtered ? filtered.FindFilter(side) : null;
    }

    private static bool Pay(Player player, ItemInstance copied, ItemInstance replaced)
    {
        bool isSameKind = replaced.GetItem() is FilterItem && replaced.GetItem() == copied.GetItem();
        if (copied.GetItem() is FilterItem && !isSameKind && !TakeOne(player, copied.GetItem()))
            return false;
        if (replaced.GetItem() is FilterItem && !isSameKind)
            player.Inventory.PlaceItemBackInInventory(player.Level, replaced.Copy());
        return true;
    }

    private static bool TakeOne(Player player, Item kind)
    {
        int slot = FindSlot(player, kind, false);
        if (slot < 0)
            slot = FindSlot(player, kind, true);
        if (slot < 0)
            return false;
        player.Inventory.RemoveItem((uint)slot, 1);
        return true;
    }

    private static int FindSlot(Player player, Item kind, bool hasData)
    {
        for (int slot = 0; slot < player.Inventory.GetContainerSize(); slot++)
        {
            ItemInstance stack = player.Inventory.GetItem((uint)slot);
            if (stack.GetItem() == kind && stack.HasTag() == hasData)
                return slot;
        }

        return -1;
    }
}
