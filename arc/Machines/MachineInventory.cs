using System;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;

namespace ArcCreate.Machines;

public sealed class MachineInventory : SimpleContainer, IWorldlyContainer
{
    private readonly int _inputs;
    private readonly int[] _slots;
    private readonly Predicate<ItemInstance> _accepts;
    private readonly Action _changed;

    internal MachineInventory(string id, int inputs, int outputs, Predicate<ItemInstance> accepts, Action changed)
        : base(id, "", false, inputs + outputs)
    {
        _inputs = inputs;
        _slots = new int[inputs + outputs];
        for (int i = 0; i < _slots.Length; i++)
            _slots[i] = i;
        _accepts = accepts;
        _changed = changed;
    }

    internal bool HasFullOutput
    {
        get
        {
            for (int i = _inputs; i < Size; i++)
                if (Items[i].GetCount() == GetMaxStackSize())
                    return true;
            return false;
        }
    }

    public int[] GetSlotsForFace(Direction face) => _slots;

    public override bool CanPlaceItem(int slot, ItemInstance item) => slot < _inputs && _accepts(item);

    public bool CanPlaceItemThroughFace(int slot, ItemInstance item, Direction face) => CanPlaceItem(slot, item);

    public bool CanTakeItemThroughFace(int slot, ItemInstance item, Direction face) => slot >= _inputs;

    public override void SetChanged() => _changed();

    internal void Insert(ItemInstance stack)
    {
        for (int i = 0; i < _inputs && !stack.IsEmpty(); i++)
            if (CanPlaceItem(i, stack))
                Merge(i, stack);
    }

    internal void AddResult(ItemInstance stack)
    {
        for (int i = _inputs; i < Size && !stack.IsEmpty(); i++)
            if (!Items[i].IsEmpty())
                Merge(i, stack);
        for (int i = _inputs; i < Size && !stack.IsEmpty(); i++)
            Merge(i, stack);
    }

    internal bool TakeResults(Action<ItemInstance> receive) => TakeAll(_inputs, Size, receive);

    internal bool TakeInputs(Action<ItemInstance> receive) => TakeAll(0, _inputs, receive);

    internal void Load(CompoundTag tag)
    {
        ClearContent();
        ContainerHelper.LoadAllItems(tag, Items);
    }

    internal CompoundTag Save() => ContainerHelper.SaveAllItems(new CompoundTag(), Items);

    public override void ClearContent()
    {
        for (int i = 0; i < Size; i++)
            Items[i] = ItemInstance.Empty;
    }

    private void Merge(int slot, ItemInstance stack)
    {
        ItemInstance current = Items[slot];
        if (current.IsEmpty())
        {
            Items[slot] = stack.Split(Math.Min(stack.GetCount(), stack.GetMaxStackSize()));
            SetChanged();
        }
        else if (IsSameItem(current, stack))
            MoveItemsBetweenStacks(stack, current);
    }

    private bool TakeAll(int from, int to, Action<ItemInstance> receive)
    {
        bool taken = false;
        for (int i = from; i < to; i++)
        {
            ItemInstance stack = Items[i];
            if (stack.IsEmpty())
                continue;
            Items[i] = ItemInstance.Empty;
            receive(stack);
            taken = true;
        }

        if (taken)
            SetChanged();
        return taken;
    }
}
