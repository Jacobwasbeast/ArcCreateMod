using System;
using System.Threading;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.ChainConveyors.Packages;

internal sealed class ChainBox
{
    private const string PositionTag = "Position";
    private const string ItemTag = "Item";
    private const string IdTag = "NetID";

    private static int s_lastId = new Random().Next();

    internal ChainBox(float position, ItemInstance item) : this(position, item, Interlocked.Increment(ref s_lastId))
    {
    }

    private ChainBox(float position, ItemInstance item, int id)
    {
        Position = position;
        Item = item;
        Id = id;
    }

    internal float Position { get; set; }
    internal ItemInstance Item { get; }
    internal int Id { get; }
    internal bool HasFlipped { get; set; }

    internal static ChainBox Load(CompoundTag tag)
    {
        float position = tag.GetFloat(PositionTag);
        var item = new ItemInstance(tag.GetCompound(ItemTag));
        return tag.Contains(IdTag)
            ? new ChainBox(position, item, tag.GetInt(IdTag))
            : new ChainBox(position, item);
    }

    internal CompoundTag Save(bool isForClient)
    {
        var tag = new CompoundTag();
        tag.PutFloat(PositionTag, Position);
        tag.Put(ItemTag, Item.Save(new CompoundTag()));
        if (isForClient)
            tag.PutInt(IdTag, Id);
        return tag;
    }
}
