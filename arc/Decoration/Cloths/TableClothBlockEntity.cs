using System.Collections.Generic;
using Arc.Api.BlockEntities;
using ArcCreate.Advancements;
using ArcCreate.Decoration.Jutting;
using ArcCreate.Logistics.Filters;
using ArcCreate.Settings;
using ArcCreate.Stock.Requesters;
using ArcCreate.Stock.Shops;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcCreate.Decoration.Cloths;

public sealed class TableClothBlockEntity : BlockEntity, INumberedFilter, ISelectiveFilter, IOwned, IJuttingEntity
{
    private const int MostItems = 4;
    private const float Volume = 0.5f;
    private const float SoundRange = 16.0f;
    private const float SideTagHeight = -2.75f;
    private const float SideTagDepth = 16.75f;
    private const float SideTagShift = 4.0f;
    private const float TopTagHeight = 0.75f;
    private const float TopTagDepth = 15.25f;
    private const float FlatPitch = 90.0f;
    private const string ItemsTag = "Items";
    private const string FacingTag = "Facing";

    public TableClothBlockEntity()
    {
        Shop = new ClothShop(this);
    }

    internal ClothShop Shop { get; }
    internal List<ItemInstance> Items { get; } = new();
    internal Direction Facing { get; private set; } = Direction.South;

    public override ulong GetType() => CreateCloths.TableClothType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new TableClothBlockEntity();
        Clone(copy);
        return copy;
    }

    internal void OpenShop(ProgrammedOrder programmed, Player player)
    {
        Shop.Open(programmed, player);
        LogisticsAdvancements.TableClothShop.AwardTo(player);
        Facing = player.GetDirection().GetOpposite();
        Level.BlockEntityChanged(Pos, this);
        this.Sync();
    }

    AABB IJuttingEntity.AimedBox => TableClothBlock.Outline;

    internal bool IsSideCovered()
    {
        BlockPos front = Pos.Relative(Facing);
        BlockPos below = front.Below();
        return Level.GetBlockState(front).GetBlock() is TableClothBlock ||
               Level.GetBlockState(below).GetBlockFaceShape(Level, below, Facing.GetOpposite()) == BlockFaceShape.Solid;
    }

    bool IOwned.IsOwnedBy(Player player) => Shop.IsOwnedBy(player);

    bool ISelectiveFilter.AllowsFilter(ItemInstance item) => item.GetItem() is not (FilterItem or ShoppingListItem);

    ItemFilter IFiltered.FindFilter(Direction side) => Shop.Price;

    void IFiltered.OnFilterChanged()
    {
    }

    FilterSlot? IFiltered.FindFilterSlot(Direction side)
    {
        if (!Shop.IsOpen)
            return null;
        FilterSlot slot = IsSideCovered()
            ? new FilterSlot(Facing, TopTagHeight, TopTagDepth, FlatPitch)
            : new FilterSlot(Facing, SideTagHeight, SideTagDepth, 0.0f).Moved(Facing.GetCounterClockWise(),
                SideTagShift);
        return slot;
    }

    NumberSetting INumbered.Number => Shop.Amount;

    bool INumbered.NeedsWrench => false;

    FilterSlot? INumbered.FindNumberSlot(Direction side)
    {
        return Shop.Price.Item.IsEmpty() ? null : ((IFiltered)this).FindFilterSlot(side);
    }

    void INumbered.OnNumberChanged()
    {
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
        Shop.Load(tag);
        Items.Clear();
        ListTag items = tag.GetList(ItemsTag, Tag.TagCompound);
        for (int i = 0; i < items.Size(); i++)
            Items.Add(new ItemInstance(items.GetCompound(i)));
        if (tag.Contains(FacingTag))
            Facing = Direction.From2DDataValue(tag.GetInt(FacingTag));
    }

    private void Write(CompoundTag tag)
    {
        Shop.Save(tag);
        if (Items.Count == 0 && !Shop.IsOpen)
            return;
        var items = new ListTag();
        foreach (ItemInstance item in Items)
            items.Add(item.Save(new CompoundTag()));
        tag.Put(ItemsTag, items);
        tag.PutInt(FacingTag, Facing.Data2D);
    }
}
