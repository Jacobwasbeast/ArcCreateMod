using System;
using System.Collections.Generic;
using Arc.Api.BlockEntities;
using Arc.Api.Transfer;
using Arc.Api.Util;
using ArcCreate.Belts;
using ArcCreate.Logistics.Filters;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcCreate.Logistics.Funnels;

public sealed class FunnelBlockEntity : BlockEntity, ITickable, IBeltTarget, IFiltered,
    IBlockEntityClientSerializable
{
    private const string WaitTag = "TransferCooldown";
    internal const string FilterTag = "Filter";
    private const int FullStack = 64;
    private const int FlapEvent = 1;
    private const int MoveInterval = 8;
    private const int RetryInterval = 5;
    private const double MouthDepth = 0.25;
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
    private readonly FlapSwing _flap = new();
    private ItemEntity _blocking;
    private int _wait;
    private long _insertAfter;

    public FunnelBlockEntity()
    {
        _accepts = Filter.Accepts;
    }

    internal static event Action<Level, BlockPos, ItemInstance> Moved;

    public bool CarriesFunnels => false;

    internal ItemFilter Filter { get; } = new(FilterTag);

    private BlockState State => Level.GetBlockState(Pos);

    public override ulong GetType() => CreateMod.FunnelType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new FunnelBlockEntity();
        Clone(copy);
        return copy;
    }

    internal float GetFlap(float partialTicks) => _flap.Get(partialTicks);

    internal void Hurry() => _wait = 0;

    public void SetFilter(ItemInstance item)
    {
        Filter.Set(item);
        _insertAfter = 0;
        Hurry();
        SetChanged();
        this.Sync();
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

        Moved?.Invoke(Level, Pos, stack);
        stack.Shrink(moved);
        Flap(facing, true);
        return true;
    }

    internal void Collect(ItemEntity dropped, Direction facing)
    {
        double depth = (dropped.X - Pos.X - 0.5) * facing.StepX + (dropped.Y - Pos.Y - 0.5) * facing.StepY +
                       (dropped.Z - Pos.Z - 0.5) * facing.StepZ;
        if (depth < -MouthDepth)
            return;
        ItemInstance stack = dropped.GetItem().Copy();
        if (!Insert(stack))
            return;
        if (stack.IsEmpty())
            dropped.Remove();
        else
            dropped.SetItem(stack);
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

    private ItemInstance Take(IStorage<ItemVariant> storage)
    {
        int most = State.GetBlock() is BaseFunnelBlock { HasFilter: true } ? FullStack : 1;
        ItemInstance taken = ItemStorages.Take(storage, most, false, _accepts);
        _wait = taken.IsEmpty() ? RetryInterval : MoveInterval;
        return taken;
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

        List<Entity> found = Level.GetEntitiesOfClass(typeof(ItemEntity), area);
        if (found.Count > 0)
        {
            _blocking = (ItemEntity)found[0];
            return;
        }

        ItemInstance stack = Take(storage);
        if (stack.IsEmpty())
            return;
        bool upright = facing.Axis == DirectionAxis.Y;
        double reach = facing == Direction.UP ? UpReach : upright ? DownReach : MouthDepth;
        _blocking = new ItemEntity(Level, Pos.X + 0.5 + facing.StepX * reach,
            Pos.Y + 0.5 + facing.StepY * reach - (upright ? 0.0 : SideDrop), Pos.Z + 0.5 + facing.StepZ * reach, stack)
        {
            Xd = 0.0,
            Yd = facing == Direction.UP ? UpSpeed : 0.0,
            Zd = 0.0
        };
        _blocking.SetDefaultPickUpDelay();
        Level.AddEntity(_blocking);
        Moved?.Invoke(Level, Pos, stack);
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

        ItemInstance stack = Take(storage);
        if (stack.IsEmpty())
            return;
        Moved?.Invoke(Level, Pos, stack);
        var item = new BeltItem(stack, Level.Random);
        target.Receive(item, facing);
        if (!item.Stack.IsEmpty())
            ItemStorages.Insert(storage, item.Stack, false, out _);
        Flap(facing, false);
    }

    private void Flap(Direction facing, bool inward)
    {
        Level.PlaySound(null, Pos, SoundEvents.ItemframeRotateItem, SoundSource.Blocks, SnapVolume, SnapPitch,
            SoundRange);
        Level.PlaySound(null, Pos, SoundEvents.ClothBreak, SoundSource.Blocks, RustleVolume, RustlePitch, SoundRange);
        if (facing.Axis != DirectionAxis.Y)
            Level.BlockEvent(Pos, State.GetBlock(), FlapEvent, inward ? 1 : 0);
    }

    public void FromClientTag(CompoundTag tag) => Filter.Load(tag);

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        Filter.Save(tag);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Filter.Load(tag);
        _wait = tag.GetInt(WaitTag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        Filter.Save(tag);
        tag.PutInt(WaitTag, _wait);
        return tag;
    }
}
