using Arc.Api.BlockEntities;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcCreate.Logistics.Filters;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Controls;

public sealed class ControlsBlockEntity : BlockEntity, ITickable, IBlockEntityClientSerializable, ISelectiveFilter
{
    internal const float OffAngle = 180.0f;
    private const string FilterTag = "Filter";
    private const string OffTag = "Disabled";
    private const string PoweredTag = "Powered";
    private const float ButtonEase = 0.125f;

    private static readonly Tag<Item> s_controlled =
        TagRegistry.Item(new Identifier(CreateMod.Id, "contraption_controlled"));

    private bool _isStarted;
    private bool _isPowered;
    private float _lastButton;
    private float _button;

    internal ItemFilter Filter { get; } = new(FilterTag);
    internal bool IsSwitchedOff { get; private set; }
    internal float Indicator { get; set; }

    internal static ItemInstance GetFilter(CompoundTag tag)
    {
        var filter = new ItemFilter(FilterTag);
        filter.Load(tag);
        return filter.Item;
    }

    internal static bool IsOff(CompoundTag tag) => tag.GetBoolean(OffTag);

    internal static void SetOff(CompoundTag tag, bool isOff) => tag.PutBoolean(OffTag, isOff);

    public override ulong GetType() => CreateActors.ControlsType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new ControlsBlockEntity { IsSwitchedOff = IsSwitchedOff, _isPowered = _isPowered };
        copy.Filter.Set(Filter.Item);
        Clone(copy);
        return copy;
    }

    FilterSlot? IFiltered.FindFilterSlot(Direction side) => ControlsBlock.GetSlot(Level.GetBlockState(Pos));

    ItemFilter IFiltered.FindFilter(Direction side) => Filter;

    void IFiltered.OnFilterChanged() => Publish();

    bool ISelectiveFilter.AllowsFilter(ItemInstance item)
    {
        return item.IsEmpty() || s_controlled.Contains(item.GetItem());
    }

    internal void Switch(Player player)
    {
        IsSwitchedOff = !IsSwitchedOff;
        Publish();
        ControlsStatus.Report(player, Pos, Filter.Item, !IsSwitchedOff);
    }

    internal void FollowPower()
    {
        bool isPowered = Level.HasNeighborSignal(Pos);
        if (_isPowered == isPowered)
            return;
        _isPowered = isPowered;
        IsSwitchedOff = isPowered;
        Publish();
    }

    internal void Press() => _lastButton = _button = 1.0f;

    internal float GetButton(float partialTicks) => _lastButton + (_button - _lastButton) * partialTicks;

    internal void ReleaseButton()
    {
        _lastButton = _button;
        _button -= _button * ButtonEase;
    }

    public override void Tick()
    {
        if (Level.IsClientSide)
        {
            ReleaseButton();
            Indicator = IsSwitchedOff ? OffAngle : 0.0f;
        }
        else if (!_isStarted)
        {
            _isStarted = true;
            FollowPower();
        }
    }

    public void FromClientTag(CompoundTag tag)
    {
        Filter.Load(tag);
        IsSwitchedOff = IsOff(tag);
        _isPowered = tag.GetBoolean(PoweredTag);
    }

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        Filter.Save(tag);
        SetOff(tag, IsSwitchedOff);
        tag.PutBoolean(PoweredTag, _isPowered);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        FromClientTag(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        return ToClientTag(tag);
    }

    private void Publish()
    {
        this.Sync();
        Level.BlockEntityChanged(Pos, this);
    }
}
