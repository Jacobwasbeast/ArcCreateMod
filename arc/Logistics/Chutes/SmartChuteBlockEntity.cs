using ArcCreate.Logistics.Filters;
using ArcCreate.Settings;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Logistics.Chutes;

public sealed class SmartChuteBlockEntity : ChuteBlockEntity, INumberedFilter
{
    private const string FilterTag = "Filter";
    private const float SlotHeight = 11.0f;
    private const float SlotDepth = 15.5f;
    private const int FullStack = 64;

    private readonly ItemFilter _filter = new(FilterTag);
    private readonly FilterAmount _amount = new();

    NumberSetting INumbered.Number => _amount.Setting;

    bool INumbered.NeedsWrench => false;

    internal override bool IsActive => State is { } state && state.GetBlock() is SmartChuteBlock &&
                                       !SmartChuteBlock.IsPowered(state);

    protected override int MostTaken => HasAmount ? _amount.Most : FullStack;

    protected override bool TakesExactly => HasAmount && _amount.IsExact;

    private bool HasAmount
    {
        get
        {
            BlockPos source = Pos.Relative(Air.Motion < 0.0f ? Direction.UP : Direction.Down);
            Block block = Level.GetBlockState(source).GetBlock();
            return block is not BaseChuteBlock && !block.MayReplaceWithPlace(Level, source);
        }
    }

    public override ulong GetType() => CreateLogistics.SmartChuteType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new SmartChuteBlockEntity();
        Clone(copy);
        return copy;
    }

    internal override bool Accepts(ItemInstance stack) => base.Accepts(stack) && IsActive && _filter.Accepts(stack);

    FilterSlot? IFiltered.FindFilterSlot(Direction side) => FindSlot(side);

    ItemFilter IFiltered.FindFilter(Direction side) => _filter;

    void IFiltered.OnFilterChanged()
    {
        _amount.Fit(_filter.Item);
        Hurry();
    }

    FilterSlot? INumbered.FindNumberSlot(Direction side) => HasAmount ? FindSlot(side) : null;

    void INumbered.OnNumberChanged() => Hurry();

    protected override void Read(CompoundTag tag)
    {
        base.Read(tag);
        _filter.Load(tag);
        _amount.Load(tag, _filter.Item);
    }

    protected override void Write(CompoundTag tag)
    {
        base.Write(tag);
        _filter.Save(tag);
        _amount.Save(tag);
    }

    private static FilterSlot? FindSlot(Direction side)
    {
        return side.Axis == DirectionAxis.Y ? null : new FilterSlot(side, SlotHeight, SlotDepth, 0.0f);
    }
}
