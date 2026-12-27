using System.Collections.Generic;
using Arc.Api.BlockEntities;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcCreate.Decoration.Cloths;

public sealed class TableClothBlockEntity : BlockEntity, IBlockEntityClientSerializable
{
    private const int MostItems = 4;
    private const float Volume = 0.5f;
    private const float SoundRange = 16.0f;
    private const string ItemsTag = "Items";
    private const string FacingTag = "Facing";

    internal List<ItemInstance> Items { get; } = new();
    internal Direction Facing { get; private set; } = Direction.South;

    public override ulong GetType() => CreateCloths.TableClothType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new TableClothBlockEntity();
        Clone(copy);
        return copy;
    }

    internal void Lay(Player player, ItemInstance held)
    {
        if (Items.Count >= MostItems)
            return;
        ItemInstance laid = held.Copy();
        laid.SetCount(1);
        Items.Add(laid);
        held.Shrink(1);
        Facing = player.GetDirection().GetOpposite();
        Update(SoundEvents.ItemframeAddItem);
    }

    internal void TakeLast(Player player, InteractionHand hand)
    {
        player.SetItemInHand(hand, Items[^1]);
        Items.RemoveAt(Items.Count - 1);
        Update(SoundEvents.ItemframeRemoveItem);
    }

    public void FromClientTag(CompoundTag tag) => Read(tag);

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        Write(tag);
        return tag;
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

    private void Update(SoundEvent sound)
    {
        Level.PlaySound(null, Pos, sound, SoundSource.Blocks, Volume, 1.0f, SoundRange);
        Level.BlockEntityChanged(Pos, this);
        this.Sync();
    }

    private void Read(CompoundTag tag)
    {
        Items.Clear();
        ListTag items = tag.GetList(ItemsTag, Tag.TagCompound);
        for (int i = 0; i < items.Size(); i++)
            Items.Add(new ItemInstance(items.GetCompound(i)));
        if (tag.Contains(FacingTag))
            Facing = Direction.From2DDataValue(tag.GetInt(FacingTag));
    }

    private void Write(CompoundTag tag)
    {
        if (Items.Count == 0)
            return;
        var items = new ListTag();
        foreach (ItemInstance item in Items)
            items.Add(item.Save(new CompoundTag()));
        tag.Put(ItemsTag, items);
        tag.PutInt(FacingTag, Facing.Data2D);
    }
}
