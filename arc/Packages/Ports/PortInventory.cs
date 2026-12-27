using System;
using ArcCreate.Logistics;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Packages.Ports;

internal sealed class PortInventory : CountedInventory, IWorldlyContainer
{
    internal const int Slots = 18;

    private static readonly int[] s_slots = MakeSlots();

    private readonly Predicate<ItemInstance> _collects;

    internal PortInventory(Predicate<ItemInstance> collects, Action changed) : base("", Slots, changed)
    {
        _collects = collects;
    }

    public int[] GetSlotsForFace(Direction face) => s_slots;

    public override bool CanPlaceItem(int slot, ItemInstance item) => PackageItem.IsPackage(item);

    public bool CanPlaceItemThroughFace(int slot, ItemInstance item, Direction face)
    {
        return CanPlaceItem(slot, item) && !_collects(item);
    }

    public bool CanTakeItemThroughFace(int slot, ItemInstance item, Direction face) => _collects(item);

    private static int[] MakeSlots()
    {
        var slots = new int[Slots];
        for (int i = 0; i < slots.Length; i++)
            slots[i] = i;
        return slots;
    }
}
