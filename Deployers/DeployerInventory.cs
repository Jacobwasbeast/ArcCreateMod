using System;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;

namespace ArcCreate.Deployers;

internal sealed class DeployerInventory : SimpleContainer, IWorldlyContainer
{
    private const int HeldSlot = 40;
    private static readonly int[] s_slots = MakeSlots();

    private readonly Func<ItemInstance, bool> _isWanted;
    private readonly Func<ItemInstance, bool> _isKept;
    private readonly Action _changed;

    internal DeployerInventory(Func<ItemInstance, bool> isWanted, Func<ItemInstance, bool> isKept, Action changed)
        : base("block.create.deployer", "", false, HeldSlot + 1)
    {
        _isWanted = isWanted;
        _isKept = isKept;
        _changed = changed;
    }

    internal ItemInstance Held
    {
        get => Items[HeldSlot];
        set => Items[HeldSlot] = value;
    }

    internal bool HasOverflow
    {
        get
        {
            for (int i = 0; i < HeldSlot; i++)
                if (!Items[i].IsEmpty())
                    return true;
            return false;
        }
    }

    public int[] GetSlotsForFace(Direction face) => s_slots;

    public override bool CanPlaceItem(int slot, ItemInstance item) => slot == HeldSlot && _isWanted(item);

    public bool CanPlaceItemThroughFace(int slot, ItemInstance item, Direction face) => CanPlaceItem(slot, item);

    public bool CanTakeItemThroughFace(int slot, ItemInstance item, Direction face)
    {
        return slot != HeldSlot || !_isKept(item);
    }

    public override void SetChanged() => _changed();

    internal ItemInstance AddOverflow(ItemInstance stack)
    {
        for (int i = 0; i < HeldSlot; i++)
        {
            if (!Items[i].IsEmpty())
                continue;
            Items[i] = stack;
            return ItemInstance.Empty;
        }

        return stack;
    }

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

    private static int[] MakeSlots()
    {
        var slots = new int[HeldSlot + 1];
        for (int i = 0; i < slots.Length; i++)
            slots[i] = i;
        return slots;
    }
}
