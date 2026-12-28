using System;
using ArcCreate.Contraptions.Mounted;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;

namespace ArcCreate.Equipment.Toolboxes;

public sealed class ToolboxInventory : SimpleContainer, IWorldlyContainer
{
    internal const int Compartments = 8;
    internal const int StacksPerCompartment = 4;
    internal const int Slots = Compartments * StacksPerCompartment;

    private const string CompartmentsTag = "Compartments";

    private static readonly int[] s_slots = MakeSlots();

    private readonly ItemInstance[] _filters = new ItemInstance[Compartments];
    private readonly Action _changed;

    internal ToolboxInventory(string name, Action changed) : base(name, "", false, Slots)
    {
        _changed = changed;
        Array.Fill(_filters, ItemInstance.Empty);
    }

    public int[] GetSlotsForFace(Direction face) => s_slots;

    public override bool CanPlaceItem(int slot, ItemInstance item)
    {
        return CanHold(item) && Fits(slot / StacksPerCompartment, item);
    }

    public bool CanPlaceItemThroughFace(int slot, ItemInstance item, Direction face) => CanPlaceItem(slot, item);

    public bool CanTakeItemThroughFace(int slot, ItemInstance item, Direction face) => true;

    public override void SetItem(uint slot, ItemInstance item)
    {
        if (!item.IsEmpty() && _filters[slot / StacksPerCompartment].IsEmpty())
            SetFilter((int)slot / StacksPerCompartment, item);
        base.SetItem(slot, item);
    }

    public override void SetChanged() => _changed();

    public override void ClearContent()
    {
        for (int slot = 0; slot < Slots; slot++)
            Items[slot] = ItemInstance.Empty;
        Array.Fill(_filters, ItemInstance.Empty);
    }

    internal static bool CanHold(ItemInstance item)
    {
        return item.GetItem() is not ToolboxItem and not CartStructureItem &&
               Block.ByItem(item.GetItem()) is not ShulkerBoxBlock;
    }

    internal static bool CanShare(ItemInstance first, ItemInstance second)
    {
        if (!first.IsStackable() && !second.IsStackable() && first.IsDamageableItem() && second.IsDamageableItem())
            return first.GetItem() == second.GetItem();
        return !first.IsEmpty() && !second.IsEmpty() && IsSameItem(first, second);
    }

    internal static int GetFirstSlot(int compartment) => compartment * StacksPerCompartment;

    internal ItemInstance GetFilter(int compartment) => _filters[compartment];

    internal void ClearFilter(int compartment)
    {
        _filters[compartment] = ItemInstance.Empty;
        SetChanged();
    }

    internal bool Fits(int compartment, ItemInstance item)
    {
        return _filters[compartment].IsEmpty() || CanShare(_filters[compartment], item);
    }

    internal int FindCompartment(ItemInstance item)
    {
        for (int slot = 0; slot < Slots; slot++)
            if (!Items[slot].IsEmpty() && IsSameItem(Items[slot], item))
                return slot / StacksPerCompartment;
        return -1;
    }

    internal bool HasItems(int compartment) => FindItem(compartment) != null;

    internal ItemInstance GetSample(int compartment)
    {
        ItemInstance first = Items[GetFirstSlot(compartment)];
        return first.IsEmpty() ? _filters[compartment] : first;
    }

    internal int CountItems(int compartment)
    {
        int count = 0;
        for (int i = 0; i < StacksPerCompartment; i++)
            count += Items[GetFirstSlot(compartment) + i].GetCount();
        return count;
    }

    internal int Deposit(ItemInstance stack)
    {
        int deposited = 0;
        if (stack.IsEmpty() || !CanHold(stack))
            return deposited;
        ItemInstance left = stack.Copy();
        for (int compartment = 0; compartment < Compartments && !left.IsEmpty(); compartment++)
        {
            if (_filters[compartment].IsEmpty() || !CanShare(_filters[compartment], left))
                continue;
            int moved = Deposit(left, compartment, false);
            deposited += moved;
            left.Shrink(moved);
        }

        return deposited;
    }

    internal int Deposit(ItemInstance stack, int compartment, bool simulate)
    {
        if (stack.IsEmpty() || _filters[compartment].IsEmpty() || !CanHold(stack) || !Fits(compartment, stack))
            return 0;
        int left = stack.GetCount();
        for (int i = StacksPerCompartment - 1; i >= 0 && left > 0; i--)
        {
            int slot = GetFirstSlot(compartment) + i;
            ItemInstance current = Items[slot];
            if (!current.IsEmpty() && !IsSameItem(current, stack))
                continue;
            int moved = Math.Min(left, stack.GetMaxStackSize() - current.GetCount());
            if (moved <= 0)
                continue;
            left -= moved;
            if (!simulate)
                Items[slot] = CopyWithCount(stack, current.GetCount() + moved);
        }

        int deposited = stack.GetCount() - left;
        if (!simulate && deposited > 0)
        {
            Settle(compartment);
            SetChanged();
        }

        return deposited;
    }

    internal ItemInstance Take(int amount, int compartment, bool simulate)
    {
        int left = amount;
        ItemInstance kind = ItemInstance.Empty;
        for (int i = StacksPerCompartment - 1; i >= 0 && left > 0; i--)
        {
            int slot = GetFirstSlot(compartment) + i;
            ItemInstance current = Items[slot];
            int taken = Math.Min(left, current.GetCount());
            if (taken == 0)
                continue;
            kind = current;
            left -= taken;
            if (!simulate)
                Items[slot] = CopyWithCount(current, current.GetCount() - taken);
        }

        if (left == amount)
            return ItemInstance.Empty;
        if (!simulate)
            SetChanged();
        return CopyWithCount(kind, amount - left);
    }

    internal void Settle()
    {
        for (int compartment = 0; compartment < Compartments; compartment++)
            Settle(compartment);
    }

    internal void Load(CompoundTag tag)
    {
        ClearContent();
        ContainerHelper.LoadAllItems(tag, Items);
        for (int i = 0; i < Compartments; i++)
        {
            _filters[i] = ReadFilter(tag, i);
            if (_filters[i].IsEmpty() && FindItem(i) is { } kept)
                SetFilter(i, kept);
        }
    }

    internal CompoundTag Save()
    {
        CompoundTag tag = ContainerHelper.SaveAllItems(new CompoundTag(), Items);
        var filters = new ListTag();
        foreach (ItemInstance filter in _filters)
            filters.Add(filter.Save(new CompoundTag()));
        tag.Put(CompartmentsTag, filters);
        return tag;
    }

    internal static ItemInstance ReadFilter(CompoundTag tag, int compartment)
    {
        ListTag saved = tag.GetList(CompartmentsTag, Tag.TagCompound);
        return compartment < saved.Size() ? new ItemInstance(saved.GetCompound(compartment)) : ItemInstance.Empty;
    }

    private ItemInstance FindItem(int compartment)
    {
        for (int i = 0; i < StacksPerCompartment; i++)
            if (!Items[GetFirstSlot(compartment) + i].IsEmpty())
                return Items[GetFirstSlot(compartment) + i];
        return null;
    }

    private void SetFilter(int compartment, ItemInstance item) => _filters[compartment] = CopyWithCount(item, 1);

    private void Settle(int compartment)
    {
        int first = GetFirstSlot(compartment);
        int total = 0;
        bool shouldBeEmpty = false;
        ItemInstance sample = ItemInstance.Empty;
        for (int i = 0; i < StacksPerCompartment; i++)
        {
            ItemInstance stack = Items[first + i];
            total += stack.GetCount();
            if (!shouldBeEmpty)
                shouldBeEmpty = stack.IsEmpty() || stack.GetCount() != stack.GetMaxStackSize();
            else if (!stack.IsEmpty())
                sample = stack;
        }

        if (sample.IsEmpty())
            return;
        if (sample.IsStackable())
            Spread(first, sample, total);
        else
            CloseGaps(first);
    }

    private void Spread(int first, ItemInstance sample, int total)
    {
        for (int i = 0; i < StacksPerCompartment; i++)
        {
            int count = Math.Min(total, sample.GetMaxStackSize());
            Items[first + i] = CopyWithCount(sample, count);
            total -= count;
        }
    }

    private void CloseGaps(int first)
    {
        int filled = 0;
        for (int i = 0; i < StacksPerCompartment; i++)
        {
            ItemInstance stack = Items[first + i];
            if (stack.IsEmpty())
                continue;
            Items[first + i] = ItemInstance.Empty;
            Items[first + filled++] = stack;
        }
    }

    private static ItemInstance CopyWithCount(ItemInstance stack, int count)
    {
        if (count <= 0)
            return ItemInstance.Empty;
        ItemInstance copy = stack.Copy();
        copy.SetCount(count);
        return copy;
    }

    private static int[] MakeSlots()
    {
        var slots = new int[Slots];
        for (int i = 0; i < slots.Length; i++)
            slots[i] = i;
        return slots;
    }
}
