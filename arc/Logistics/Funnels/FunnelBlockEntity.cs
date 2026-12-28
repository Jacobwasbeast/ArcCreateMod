using System;
using System.Collections.Generic;
using Arc.Api.BlockEntities;
using Arc.Api.Transfer;
using Arc.Api.Util;
using ArcCreate.Advancements;
using ArcCreate.Belts;
using ArcCreate.Logistics.Filters;
using ArcCreate.Settings;
using ArcCreate.Settings.Server;
using ArcCreate.Worlds;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcCreate.Logistics.Funnels;

public sealed class FunnelBlockEntity : BlockEntity, ITickable, IBeltTarget, INumberedFilter
{
    private const string WaitTag = "TransferCooldown";
    internal const string FilterTag = "Filter";
    private const int FlapEvent = 1;
    private const int RetryInterval = 5;
    private const double MouthDepth = 0.25;
    private const double PackageDepth = 0.125;
    private const double SettleLift = 0.25;
    private const double SettleDrop = 0.5;
    private const double SideDrop = 0.45;
    private const double UpReach = 0.15;
    private const double DownReach = 0.5;
    private const double UpSpeed = 0.25;
    private const float SnapVolume = 0.125f;
    private const float SnapPitch = 1.5f;
    private const float RustleVolume = 0.0425f;
    private const float RustlePitch = 0.75f;
    private const float SoundRange = 16.0f;

    private readonly Predicate<ItemInstance> _accepts;
    private readonly Predicate<ItemInstance> _fitsBelow;
    private readonly FilterAmount _amount = new();
    private readonly FlapSwing _flap = new();
    private Entity _blocking;
    private int _wait;
    private long _insertAfter;

    public FunnelBlockEntity()
    {
        _accepts = Filter.Accepts;
        _fitsBelow = FitsBelow;
    }

    internal static event Action<Level, BlockPos, ItemInstance> Moved;

    public bool CarriesFunnels => false;

    internal ItemFilter Filter { get; } = new(FilterTag);

    NumberSetting INumbered.Number => _amount.Setting;

    bool INumbered.NeedsWrench => false;

    private bool HasAmount => State.GetBlock() is BaseFunnelBlock { HasFilter: true } block &&
                              block.CountsItems(Level, Pos, State);

    private BlockState State => Level.GetBlockState(Pos);

    public override ulong GetType() => CreateMod.FunnelType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new FunnelBlockEntity();
        Clone(copy);
        return copy;
    }

    internal float GetFlap(float partialTicks) => _flap.Get(partialTicks);

    internal void Push(bool inward) => _flap.Push(inward);

    internal void Hurry() => _wait = 0;

    internal void TakeSettings(FunnelBlockEntity other)
    {
        Filter.Set(other.Filter.Item);
        _amount.Fit(Filter.Item);
        _amount.Setting.Set(other._amount.Setting.Value);
        SetChanged();
        this.Sync();
    }

    FilterSlot? IFiltered.FindFilterSlot(Direction side)
    {
        BlockState state = State;
        return state.GetBlock() is BaseFunnelBlock { HasFilter: true } ? FunnelFilterSlots.Find(state, side) : null;
    }

    ItemFilter IFiltered.FindFilter(Direction side) => Filter;

    void IFiltered.OnFilterChanged()
    {
        _amount.Fit(Filter.Item);
        _insertAfter = 0;
        Hurry();
    }

    FilterSlot? INumbered.FindNumberSlot(Direction side) => HasAmount ? ((IFiltered)this).FindFilterSlot(side) : null;

    void INumbered.OnNumberChanged() => Hurry();

    internal bool InsertFromBelt(ItemInstance stack)
    {
        if (!_amount.IsExact || !HasAmount)
            return Insert(stack);
        if (stack.GetCount() < _amount.Most)
            return false;
        ItemInstance part = stack.Copy();
        part.SetCount(_amount.Most);
        if (CountRoom(part) < _amount.Most || !Insert(part))
            return false;
        stack.Shrink(_amount.Most);
        return true;
    }

    internal bool Insert(ItemInstance stack)
    {
        BlockState state = State;
        long now = Level.GetGameTime();
        if (now < _insertAfter || BaseFunnelBlock.FindFacing(state) is not { } facing ||
            state.GetValue(BaseFunnelBlock.Powered) || !Filter.Accepts(stack))
            return false;
        if (FindStorage(facing) is not { } storage || !ItemStorages.Insert(storage, stack, false, out int moved))
        {
            _insertAfter = now + RetryInterval;
            return false;
        }

        Pass(stack);
        stack.Shrink(moved);
        Flap(facing, true);
        return true;
    }

    internal void Collect(Entity loose, Direction facing)
    {
        double depth = loose is ItemEntity ? MouthDepth : PackageDepth;
        double x = Pos.X + 0.5 - facing.StepX * depth;
        double y = Pos.Y + 0.5 - facing.StepY * depth;
        double z = Pos.Z + 0.5 - facing.StepZ * depth;
        if ((loose.X - x) * facing.StepX + (loose.Y - y) * facing.StepY + (loose.Z - z) * facing.StepZ < 0.0)
            return;
        ItemInstance stack = LooseItems.Find(loose).Copy();
        if (Filter.Accepts(stack) &&
            !LooseItems.Settle(loose, x, y + (facing == Direction.UP ? SettleLift : -SettleDrop), z))
            return;
        if (Insert(stack))
            LooseItems.Leave(loose, stack);
    }

    public bool AcceptsFrom(Direction movement) => CanReceive(movement);

    public bool CanReceive(Direction movement)
    {
        BlockState state = State;
        return state.GetBlock() is FunnelBlock block && block.FacingOf(state) == Direction.UP &&
               block.GetMode(Level, Pos, state) == FunnelMode.Collect;
    }

    public int CountRoom(ItemInstance stack, Direction movement)
    {
        return CanReceive(movement) ? CountRoom(stack) : 0;
    }

    internal int CountRoom(ItemInstance stack)
    {
        BlockState state = State;
        return Level.GetGameTime() >= _insertAfter && BaseFunnelBlock.FindFacing(state) is { } facing &&
               !state.GetValue(BaseFunnelBlock.Powered) && Filter.Accepts(stack) &&
               FindStorage(facing) is { } storage && ItemStorages.Insert(storage, stack, true, out int room)
            ? room
            : 0;
    }

    public void Receive(BeltItem item, Direction movement) => Insert(item.Stack);

    public override void Tick()
    {
        if (Level.IsClientSide)
        {
            _flap.Tick();
            return;
        }

        if (_wait > 0)
        {
            _wait--;
            return;
        }

        BlockState state = State;
        if (state.GetBlock() is not BaseFunnelBlock block)
            return;
        FunnelMode mode = block.GetMode(Level, Pos, state);
        if (mode == FunnelMode.Extract)
            Drop(block.FacingOf(state));
        else if (mode == FunnelMode.PushToBelt)
            Load(block.FacingOf(state));
    }

    public override bool TriggerEvent(int id, int param)
    {
        if (id != FlapEvent)
            return base.TriggerEvent(id, param);
        _flap.Push(param != 0);
        return true;
    }

    private IStorage<ItemVariant> FindStorage(Direction facing)
    {
        return ItemStorage.Sided.Find(Level, Pos.Relative(facing.GetOpposite()), facing);
    }

    private ItemInstance Take(IStorage<ItemVariant> storage, Predicate<ItemInstance> accepts)
    {
        bool hasAmount = HasAmount;
        ItemInstance taken = ItemStorages.Take(storage, hasAmount ? _amount.Most : 1, hasAmount && _amount.IsExact,
            accepts);
        _wait = taken.IsEmpty() ? RetryInterval : LogisticsSettings.ExtractionInterval.Value;
        return taken;
    }

    private bool FitsBelow(ItemInstance stack)
    {
        return Filter.Accepts(stack) && Level.GetBlockEntity(Pos.Below()) is IBeltTarget target &&
               target.CountRoom(stack, BaseFunnelBlock.FindFacing(State)) == stack.GetCount();
    }

    private void Drop(Direction facing)
    {
        AABB area = AABB.NewTemp(Pos.X, facing == Direction.UP ? Pos.Y : Pos.Y - 1.0, Pos.Z, Pos.X + 1.0, Pos.Y + 1.0,
            Pos.Z + 1.0);
        if (_blocking is { Removed: false } && _blocking.BoundingBox.Intersects(area))
            return;
        _blocking = null;
        if (FindStorage(facing) is not { } storage)
        {
            _wait = RetryInterval;
            return;
        }

        _blocking = LooseItems.FindIn(Level, area);
        if (_blocking != null)
            return;

        ItemInstance stack = Take(storage, _accepts);
        if (stack.IsEmpty())
            return;
        bool upright = facing.Axis == DirectionAxis.Y;
        double reach = facing == Direction.UP ? UpReach : upright ? DownReach : MouthDepth;
        var dropped = new ItemEntity(Level, Pos.X + 0.5 + facing.StepX * reach,
            Pos.Y + 0.5 + facing.StepY * reach - (upright ? 0.0 : SideDrop), Pos.Z + 0.5 + facing.StepZ * reach, stack)
        {
            Xd = 0.0,
            Yd = facing == Direction.UP ? UpSpeed : 0.0,
            Zd = 0.0
        };
        dropped.SetDefaultPickUpDelay();
        Level.AddEntity(dropped);
        _blocking = dropped;
        Pass(stack);
        Flap(facing, false);
    }

    private void Load(Direction facing)
    {
        if (Level.GetBlockEntity(Pos.Below()) is not IBeltTarget { CarriesFunnels: true } target ||
            !target.CanReceive(facing))
            return;
        if (FindStorage(facing) is not { } storage)
        {
            _wait = RetryInterval;
            return;
        }

        ItemInstance stack = Take(storage, _fitsBelow);
        if (stack.IsEmpty())
            return;
        Pass(stack);
        target.Receive(new BeltItem(stack, Level.Random), facing);
        Flap(facing, false);
    }

    private void Pass(ItemInstance stack)
    {
        Moved?.Invoke(Level, Pos, stack);
        AndesiteAdvancements.Funnel.AwardTo(this);
    }

    private void Flap(Direction facing, bool inward)
    {
        Level.PlaySound(null, Pos, SoundEvents.ItemframeRotateItem, SoundSource.Blocks, SnapVolume, SnapPitch,
            SoundRange);
        Level.PlaySound(null, Pos, SoundEvents.ClothBreak, SoundSource.Blocks, RustleVolume, RustlePitch, SoundRange);
        if (facing.Axis != DirectionAxis.Y)
            Level.BlockEvent(Pos, State.GetBlock(), FlapEvent, inward ? 1 : 0);
    }

    public void FromClientTag(CompoundTag tag)
    {
        Filter.Load(tag);
        _amount.Load(tag, Filter.Item);
    }

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        Filter.Save(tag);
        _amount.Save(tag);
        return ClientTag.Fit(tag);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Filter.Load(tag);
        _amount.Load(tag, Filter.Item);
        _wait = tag.GetInt(WaitTag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        Filter.Save(tag);
        _amount.Save(tag);
        tag.PutInt(WaitTag, _wait);
        return tag;
    }
}
