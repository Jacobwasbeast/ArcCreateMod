using System;
using Arc.Api.Transfer;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Logistics;

internal class CountedInventory : SimpleContainer
{
    private readonly Action _changed;
    private bool _isCounted;
    private int _occupied;
    private float _filled;

    internal CountedInventory(string name, int slots, Action changed = null) : base(name, "", false, slots)
    {
        _changed = changed;
        Storage = InventoryStorage.Of(this);
    }

    internal IStorage<ItemVariant> Storage { get; }

    protected virtual bool ChangesElsewhere => false;
    internal int Version { get; private set; }

    internal bool HasEmptySlot
    {
        get
        {
            Count();
            return _occupied < Size;
        }
    }

    internal float FilledStacks
    {
        get
        {
            Count();
            return _filled;
        }
    }

    public override bool IsEmpty()
    {
        Count();
        return _occupied == 0;
    }

    public override void SetChanged()
    {
        _isCounted = false;
        Version++;
        _changed?.Invoke();
    }

    internal int CountRoomBeside(ItemVariant resource)
    {
        int room = 0;
        if (IsEmpty())
            return room;
        for (uint slot = 0; slot < Size; slot++)
        {
            ItemInstance stack = GetItem(slot);
            if (!stack.IsEmpty() && resource.Matches(stack))
                room += Math.Max(0, stack.GetMaxStackSize() - stack.GetCount());
        }

        return room;
    }

    private void Count()
    {
        if (_isCounted && !ChangesElsewhere)
            return;
        _isCounted = true;
        _occupied = 0;
        _filled = 0.0f;
        for (uint slot = 0; slot < Size; slot++)
        {
            ItemInstance stack = GetItem(slot);
            if (stack.IsEmpty())
                continue;
            _occupied++;
            _filled += (float)stack.GetCount() / stack.GetMaxStackSize();
        }
    }
}
