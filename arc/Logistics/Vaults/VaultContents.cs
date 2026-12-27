using System.Collections.Generic;
using Arc.Api.Transfer;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Logistics.Vaults;

internal sealed class VaultContents : SimpleContainer, IWorldlyContainer
{
    private const int LowestSignal = 1;
    private const int SignalRange = 14;

    private readonly List<VaultInventory> _inventories;
    private int[] _slots;

    internal VaultContents(List<VaultInventory> inventories, bool isComplete)
        : base("block.create.item_vault", "", false, 0)
    {
        _inventories = inventories;
        IsCurrent = isComplete;
        Storage = new VaultStorage(inventories);
    }

    internal bool IsCurrent { get; private set; }
    internal IStorage<ItemVariant> Storage { get; }

    internal int Signal
    {
        get
        {
            float filled = 0.0f;
            foreach (VaultInventory inventory in _inventories)
                filled += inventory.FilledStacks;
            return filled == 0.0f ? 0 : (int)(filled / GetContainerSize() * SignalRange) + LowestSignal;
        }
    }

    internal void Retire() => IsCurrent = false;

    public override uint GetContainerSize() => (uint)(_inventories.Count * VaultInventory.Capacity);

    public int[] GetSlotsForFace(Direction face)
    {
        if (_slots != null)
            return _slots;
        _slots = new int[GetContainerSize()];
        for (int i = 0; i < _slots.Length; i++)
            _slots[i] = i;
        return _slots;
    }

    public bool CanPlaceItemThroughFace(int slot, ItemInstance item, Direction face) => true;

    public bool CanTakeItemThroughFace(int slot, ItemInstance item, Direction face) => true;

    public override bool IsEmpty()
    {
        foreach (VaultInventory inventory in _inventories)
            if (!inventory.IsEmpty())
                return false;
        return true;
    }

    public override ItemInstance GetItem(uint slot) => Find(slot).GetItem(slot % VaultInventory.Capacity);

    public override ItemInstance RemoveItem(uint slot, int count)
    {
        return Find(slot).RemoveItem(slot % VaultInventory.Capacity, count);
    }

    public override ItemInstance RemoveItemNoUpdate(int slot)
    {
        return Find((uint)slot).RemoveItemNoUpdate(slot % VaultInventory.Capacity);
    }

    public override void SetItem(uint slot, ItemInstance item)
    {
        Find(slot).SetItem(slot % VaultInventory.Capacity, item);
    }

    public override void SetChanged()
    {
        foreach (VaultInventory inventory in _inventories)
            inventory.SetChanged();
    }

    public override void ClearContent()
    {
        foreach (VaultInventory inventory in _inventories)
            inventory.ClearContent();
        SetChanged();
    }

    private VaultInventory Find(uint slot) => _inventories[(int)(slot / VaultInventory.Capacity)];
}
