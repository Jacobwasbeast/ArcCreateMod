using Arc.Api.BlockEntities;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;
using ConsolesForever.Util;

namespace ArcCreate.Schematics.Stations;

public abstract class StationBlockEntity : BlockEntity, IContainer, IBlockEntityClientSerializable
{
    private const double Reach = 8.0;
    private const int MostPerSlot = 64;

    private NonNullList<ItemInstance> _items;

    private protected StationBlockEntity(int slots)
    {
        SlotCount = slots;
        _items = NonNullList<ItemInstance>.WithSize((uint)slots, ItemInstance.Empty);
    }

    internal int SlotCount { get; }

    internal abstract AbstractContainerMenu MakeMenu(Inventory inventory);

    public abstract string GetName();

    public abstract bool CanPlaceItem(int slot, ItemInstance item);

    public abstract void FromClientTag(CompoundTag tag);

    public abstract CompoundTag ToClientTag(CompoundTag tag);

    internal virtual bool CanTakeItem(int slot) => true;

    public string GetCustomName() => "";

    public bool HasCustomName() => false;

    public uint GetContainerSize() => (uint)SlotCount;

    public bool IsEmpty()
    {
        for (uint slot = 0; slot < SlotCount; slot++)
            if (!GetItem(slot).IsEmpty())
                return false;
        return true;
    }

    public ItemInstance GetItem(uint slot) => _items.OpIndex(slot);

    public ItemInstance RemoveItem(uint slot, int count)
    {
        if (!CanTakeItem((int)slot))
            return ItemInstance.Empty;
        ItemInstance taken = ContainerHelper.RemoveItem(_items, slot, (uint)count);
        if (!taken.IsEmpty())
            SetChanged();
        return taken;
    }

    public ItemInstance RemoveItemNoUpdate(int slot) => ContainerHelper.TakeItem(_items, (uint)slot);

    public void SetItem(uint slot, ItemInstance item)
    {
        _items.Set(slot, item);
        SetChanged();
    }

    public int GetMaxStackSize() => MostPerSlot;

    public bool StillValid(Player player)
    {
        return !IsRemoved() && Level.GetBlockEntity(Pos) == this &&
               player.DistanceToSqr(Pos.X + 0.5, Pos.Y + 0.5, Pos.Z + 0.5) <= Reach * Reach;
    }

    public void StartOpen(Player player)
    {
    }

    public void StopOpen(Player player)
    {
    }

    public int GetContainerData(int id) => 0;

    public void SetContainerData(int id, int value)
    {
    }

    public int GetContainerDataCount() => 0;

    public void ClearContent()
    {
        for (uint slot = 0; slot < SlotCount; slot++)
            _items.Set(slot, ItemInstance.Empty);
    }

    public bool IsFull() => IContainer.IsFull(this);

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _items = NonNullList<ItemInstance>.WithSize((uint)SlotCount, ItemInstance.Empty);
        ContainerHelper.LoadAllItems(tag, _items);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        return ContainerHelper.SaveAllItems(tag, _items);
    }
}
