using Arc.Api.BlockEntities;
using ArcCreate.Worlds;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Decoration.Displays;

public sealed class PlacardBlockEntity : BlockEntity, IBlockEntityClientSerializable
{
    private const string ItemTag = "Item";

    internal ItemInstance Item { get; private set; } = ItemInstance.Empty;

    public override ulong GetType() => CreateDisplays.PlacardType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new PlacardBlockEntity();
        Clone(copy);
        return copy;
    }

    internal void SetItem(ItemInstance item)
    {
        Item = item;
        Level.BlockEntityChanged(Pos, this);
        this.Sync();
    }

    public void FromClientTag(CompoundTag tag) => Read(tag);

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        Write(tag);
        return ClientTag.Fit(tag);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Read(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        Write(tag);
        return tag;
    }

    private void Read(CompoundTag tag)
    {
        Item = tag.Contains(ItemTag) ? new ItemInstance(tag.GetCompound(ItemTag)) : ItemInstance.Empty;
    }

    private void Write(CompoundTag tag)
    {
        if (!Item.IsEmpty())
            tag.Put(ItemTag, Item.Save(new CompoundTag()));
    }
}
