using ArcCreate.Logistics.Filters;
using ArcCreate.Worlds;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Logistics.Hatches;

public sealed class ItemHatchBlockEntity : BlockEntity, IFiltered
{
    private const string FilterTag = "Filter";
    private const float SlotHeight = 5.15f;
    private const float SlotDepth = 6.5f;
    private const float SlotPitch = -45.0f;
    private const float SlotDrop = 2.0f;

    internal ItemFilter Filter { get; } = new(FilterTag);

    public override ulong GetType() => CreateLogistics.ItemHatchType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new ItemHatchBlockEntity();
        Clone(copy);
        return copy;
    }

    FilterSlot? IFiltered.FindFilterSlot(Direction side)
    {
        BlockState state = Level.GetBlockState(Pos);
        return state.GetBlock() is ItemHatchBlock
            ? new FilterSlot(ItemHatchBlock.FacingOf(state).GetOpposite(), SlotHeight, SlotDepth, SlotPitch)
            {
                AimDrop = SlotDrop
            }
            : null;
    }

    ItemFilter IFiltered.FindFilter(Direction side) => Filter;

    void IFiltered.OnFilterChanged()
    {
    }

    public void FromClientTag(CompoundTag tag) => Filter.Load(tag);

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        Filter.Save(tag);
        return ClientTag.Fit(tag);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Filter.Load(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        Filter.Save(tag);
        return tag;
    }
}
