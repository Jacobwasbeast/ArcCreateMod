using System;
using ArcCreate.Machines;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Logistics.Depots;

internal sealed class DepotContainer : MachineInventory
{
    private const int Outputs = 8;

    private readonly DepotItems _items;

    internal DepotContainer(DepotItems items, Action changed)
        : base("block.create.depot", 1, Outputs, stack => true, changed)
    {
        _items = items;
    }

    internal bool HasOutput
    {
        get
        {
            for (int i = InputCount; i < Size; i++)
                if (!Items[i].IsEmpty())
                    return true;
            return false;
        }
    }

    internal bool GiveResult(Predicate<ItemInstance> give)
    {
        for (int i = InputCount; i < Size; i++)
        {
            ItemInstance stack = Items[i];
            if (stack.IsEmpty() || !give(stack))
                continue;
            SetItem((uint)i, stack.IsEmpty() ? ItemInstance.Empty : stack);
            return true;
        }

        return false;
    }

    public override int GetMaxStackSize() => _items.StackLimit;

    public override bool IsEmpty() => _items.IsEmpty;

    public override ItemInstance GetItem(uint slot) => slot == 0 ? _items.HeldStack : base.GetItem(slot);

    public override ItemInstance RemoveItem(uint slot, int count)
    {
        if (slot != 0)
            return base.RemoveItem(slot, count);
        ItemInstance taken = _items.HeldStack.Split(count);
        _items.SetStack(_items.HeldStack);
        return taken;
    }

    public override ItemInstance RemoveItemNoUpdate(int slot)
    {
        return slot == 0 ? RemoveItem(0, _items.HeldStack.GetCount()) : base.RemoveItemNoUpdate(slot);
    }

    public override void SetItem(uint slot, ItemInstance item)
    {
        if (slot == 0)
            _items.SetStack(item);
        else
            base.SetItem(slot, item);
    }

    public override bool CanPlaceItem(int slot, ItemInstance item) => slot == 0 && _items.CanMerge(item);

    public override bool CanTakeItemThroughFace(int slot, ItemInstance item, Direction face) => true;
}
