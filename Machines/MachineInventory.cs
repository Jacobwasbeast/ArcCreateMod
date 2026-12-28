using System;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;

namespace ArcCreate.Machines;

public class MachineInventory : SimpleContainer, IWorldlyContainer
{
    private const int LowestSignal = 1;
    private const int SignalRange = 14;

    private readonly int[] _slots;
    private readonly Predicate<ItemInstance> _accepts;
    private readonly Action _changed;

    internal MachineInventory(string id, int inputs, int outputs, Predicate<ItemInstance> accepts, Action changed)
        : base(id, "", false, inputs + outputs)
    {
        InputCount = inputs;
        _slots = new int[inputs + outputs];
        for (int i = 0; i < _slots.Length; i++)
            _slots[i] = i;
        _accepts = accepts;
        _changed = changed;
    }

    internal int InputCount { get; }

    internal bool HasFullOutput
    {
        get
        {
            for (int i = InputCount; i < Size; i++)
                if (Items[i].GetCount() == GetMaxStackSize())
                    return true;
            return false;
        }
    }

    internal int InputSignal
    {
        get
        {
            float filled = 0.0f;
            for (int i = 0; i < InputCount; i++)
                if (!Items[i].IsEmpty())
                    filled += (float)Items[i].GetCount() / Math.Min(GetMaxStackSize(), Items[i].GetMaxStackSize());
            return filled == 0.0f ? 0 : (int)(filled / InputCount * SignalRange) + LowestSignal;
        }
    }

    public int[] GetSlotsForFace(Direction face) => _slots;

    public override bool CanPlaceItem(int slot, ItemInstance item) => slot < InputCount && _accepts(item);

    public bool CanPlaceItemThroughFace(int slot, ItemInstance item, Direction face) => CanPlaceItem(slot, item);

    public virtual bool CanTakeItemThroughFace(int slot, ItemInstance item, Direction face) => slot >= InputCount;

    public override void SetChanged() => _changed();

    internal void Insert(ItemInstance stack)
    {
        for (int i = 0; i < InputCount && !stack.IsEmpty(); i++)
            if (CanPlaceItem(i, stack))
                Merge(i, stack);
    }

    internal int CountRoom(ItemInstance stack)
    {
        int room = 0;
        for (int i = 0; i < InputCount; i++)
        {
            if (!CanPlaceItem(i, stack))
                continue;
            if (Items[i].IsEmpty())
                room += GetLimit(stack);
            else if (IsSameItem(Items[i], stack))
                room += GetLimit(stack) - Items[i].GetCount();
        }

        return Math.Min(room, stack.GetCount());
    }

    internal bool HasRoomForResult(ItemInstance stack)
    {
        int left = stack.GetCount();
        for (int i = InputCount; i < Size && left > 0; i++)
            if (Items[i].IsEmpty())
                left = 0;
            else if (IsSameItem(Items[i], stack))
                left -= Items[i].GetMaxStackSize() - Items[i].GetCount();
        return left <= 0;
    }

    internal void AddResult(ItemInstance stack)
    {
        for (int i = InputCount; i < Size && !stack.IsEmpty(); i++)
            if (!Items[i].IsEmpty())
                Merge(i, stack);
        for (int i = InputCount; i < Size && !stack.IsEmpty(); i++)
            Merge(i, stack);
    }

    internal bool TakeResults(Action<ItemInstance> receive) => TakeAll(InputCount, Size, receive);

    internal bool TakeInputs(Action<ItemInstance> receive) => TakeAll(0, InputCount, receive);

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

    private int GetLimit(ItemInstance stack) => Math.Min(GetMaxStackSize(), stack.GetMaxStackSize());

    private void Merge(int slot, ItemInstance stack)
    {
        ItemInstance current = Items[slot];
        if (current.IsEmpty())
        {
            Items[slot] = stack.Split(Math.Min(stack.GetCount(), GetLimit(stack)));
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
