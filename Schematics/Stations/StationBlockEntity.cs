using Arc.Api.BlockEntities;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;

namespace ArcCreate.Schematics.Stations;

public abstract class StationBlockEntity : BlockEntity, IBlockEntityClientSerializable
{
    private const double Reach = 8.0;

    private protected StationBlockEntity(int slots)
    {
        Items = new StationItems(this, slots);
    }

    internal StationItems Items { get; }
    internal abstract string TitleKey { get; }

    internal abstract AbstractContainerMenu MakeMenu(Inventory inventory);

    internal abstract bool CanPlaceItem(int slot, ItemInstance item);

    internal virtual bool CanTakeItem(int slot) => true;

    public abstract void FromClientTag(CompoundTag tag);

    public abstract CompoundTag ToClientTag(CompoundTag tag);

    internal bool IsUsableBy(Player player)
    {
        return !IsRemoved() && Level.GetBlockEntity(Pos) == this &&
               player.DistanceToSqr(Pos.X + 0.5, Pos.Y + 0.5, Pos.Z + 0.5) <= Reach * Reach;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Items.ClearContent();
        ContainerHelper.LoadAllItems(tag, Items.Items);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        return ContainerHelper.SaveAllItems(tag, Items.Items);
    }
}
