using System;
using System.Collections.Generic;
using System.Globalization;
using Arc.Api.BlockEntities;
using ArcCreate.Belts;
using ArcCreate.Equipment.Goggles.Info;
using ArcCreate.Logistics.Filters;
using ArcCreate.Machines;
using ArcCreate.Settings.Server;
using ArcCreate.Worlds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;

namespace ArcCreate.Logistics.Tunnels;

public sealed class BrassTunnelBlockEntity : TunnelBlockEntity, IFiltered, IGoggleInfo
{
    private const string FilterTag = "Filter";
    private const string ModeTag = "ScrollValue";
    private const string HeldTag = "StackToDistribute";
    private const string EnteredTag = "StackEnteredFrom";
    private const string WaitTag = "DistributionProgress";
    private const string TurnTag = "PreviousIndex";
    private const string ReleasingTag = "SyncedOutput";
    private const string InfoPrefix = "create.tooltip.brass_tunnel.";
    private const int Idle = -1;
    private const int FirstWait = 2;

    private readonly ItemFilter[] _filters = Array.ConvertAll(new[] { 0, 1, 2, 3 },
        side => new ItemFilter(FilterTag + side));
    private readonly TunnelDistributor _distributor = new();
    private readonly List<BrassTunnelBlockEntity> _group = new();
    private readonly BrassTunnelContainer _container;
    private Direction _enteredFrom;
    private int _wait = Idle;
    private bool _hasArrived;
    private bool _isReleasing;

    public BrassTunnelBlockEntity()
    {
        _container = new BrassTunnelContainer(this);
    }

    internal ItemInstance Held { get; private set; } = ItemInstance.Empty;
    internal TunnelMode Mode { get; private set; } = TunnelMode.First;
    internal IWorldlyContainer Container => _container;
    internal BeltBlockEntity Belt => Level.GetBlockEntity(Pos.Below()) as BeltBlockEntity;
    internal bool CanTake => Held.IsEmpty() && !_isReleasing;

    internal bool Distributes
    {
        get
        {
            if (!HasFlaps)
                return false;
            foreach (Direction side in DirectionPlane.Horizontal.Iterator())
                if (side.Axis != Axis && (FindFlap(side) != null || FindLinked(side) != null))
                    return true;
            return false;
        }
    }

    internal bool HasHeldItems
    {
        get
        {
            FindGroup();
            foreach (BrassTunnelBlockEntity tunnel in _group)
                if (!tunnel.Held.IsEmpty())
                    return true;
            return false;
        }
    }

    internal object JoinedSides
    {
        get
        {
            if (!Distributes)
                return null;
            Direction left = TunnelBlock.LeftOf(Axis);
            return (FindLinked(left.GetOpposite()) == null ? 0 : 1) + (FindLinked(left) == null ? 0 : 2);
        }
    }

    private DirectionAxis Axis => TunnelBlock.AxisOf(State);

    public override ulong GetType() => CreateMod.BrassTunnelType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new BrassTunnelBlockEntity();
        Clone(copy);
        return copy;
    }

    internal override ItemFilter FindFilter(Direction side) => _filters[side.Data2D];

    internal bool IsOpen(Direction side) => TunnelBlock.IsOpen(State, side);

    FilterSlot? IFiltered.FindFilterSlot(Direction side) => BrassTunnelSlots.Find(State, side);

    ItemFilter IFiltered.FindFilter(Direction side)
    {
        return side.Axis == DirectionAxis.Y ? null : FindFilter(side);
    }

    void IFiltered.OnFilterChanged()
    {
    }

    internal void ChangeMode(int step)
    {
        ChangeMode(TunnelMode.Get(Mode.Id + step));
    }

    internal void ChangeMode(TunnelMode mode)
    {
        FindGroup();
        foreach (BrassTunnelBlockEntity tunnel in _group)
            tunnel.SetMode(mode);
    }

    internal bool Accepts(ItemInstance stack, Direction from)
    {
        return from.Axis == DirectionAxis.Y || FindFilter(from).Accepts(stack);
    }

    internal void Hold(ItemInstance stack, Direction from)
    {
        Held = stack;
        _enteredFrom = from;
        _wait = Idle;
        _hasArrived = !stack.IsEmpty();
        MarkChanged();
    }

    internal void GiveItems(Player player)
    {
        FindGroup();
        foreach (BrassTunnelBlockEntity tunnel in _group)
        {
            if (tunnel.Held.IsEmpty())
                continue;
            MachineItems.Give(player, Level, tunnel.Held);
            tunnel.Hold(ItemInstance.Empty, null);
        }
    }

    internal void DropItems()
    {
        foreach (ItemFilter filter in _filters)
            filter.Drop(Level, Pos);
        if (!Held.IsEmpty())
            Block.PopResource(Level, Pos, Held);
        Held = ItemInstance.Empty;
    }

    internal override TunnelPass Enter(BeltBlockEntity belt, BeltItem item)
    {
        Direction from = belt.MovementFacing.GetOpposite();
        if (!Accepts(item.Stack, from))
            return TunnelPass.Blocked;
        if (!Distributes)
            return TunnelPass.Through;
        if (!CanTake)
            return TunnelPass.Blocked;
        if (Level.IsClientSide)
            return TunnelPass.Taken;
        Hold(item.Stack, from);
        item.Stack = ItemInstance.Empty;
        return TunnelPass.Taken;
    }

    internal override void FindSides()
    {
        base.FindSides();
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
            if (side.Axis != Axis && FindLinked(side) is { } linked && linked.Mode != Mode)
                SetMode(linked.Mode);
    }

    public override void Tick()
    {
        base.Tick();
        if (Level.IsClientSide)
            return;
        if (_wait > 0)
            _wait--;
        if (Held.IsEmpty() && !_isReleasing || Belt is not { } belt || belt.Speed == 0.0f)
            return;
        if (_wait == Idle)
            Prepare();
        else if (_wait == 0)
            Distribute();
    }

    private void Prepare()
    {
        FindGroup();
        if (Mode.IsSynchronized)
            Synchronize();
        if (Held.IsEmpty() || Mode.IsSynchronized && !_isReleasing ||
            !_distributor.FindOutputs(_group, Held, _enteredFrom))
            return;
        _wait = _hasArrived ? FirstWait : LogisticsSettings.TunnelInterval.Value;
        _hasArrived = false;
    }

    private void Distribute()
    {
        _wait = Idle;
        FindGroup();
        int before = Held.GetCount();
        if (_distributor.FindOutputs(_group, Held, _enteredFrom))
            _distributor.Distribute(Held, Mode, Level.Random);
        if (Held.GetCount() == before)
            return;
        if (Held.IsEmpty())
        {
            Held = ItemInstance.Empty;
            _enteredFrom = null;
        }

        MarkChanged();
    }

    private void Synchronize()
    {
        int filled = 0;
        foreach (BrassTunnelBlockEntity tunnel in _group)
            if (!tunnel.Held.IsEmpty())
                filled++;
        if (filled != 0 && filled != _group.Count)
            return;
        foreach (BrassTunnelBlockEntity tunnel in _group)
            tunnel.SetReleasing(filled != 0);
    }

    private void SetReleasing(bool isReleasing)
    {
        if (_isReleasing == isReleasing)
            return;
        _isReleasing = isReleasing;
        MarkChanged();
    }

    private void SetMode(TunnelMode mode)
    {
        Mode = mode;
        _isReleasing = false;
        MarkChanged();
    }

    private void FindGroup()
    {
        _group.Clear();
        _group.Add(this);
        Direction left = TunnelBlock.LeftOf(Axis);
        AddLinked(left);
        AddLinked(left.GetOpposite());
    }

    private void AddLinked(Direction side)
    {
        for (BrassTunnelBlockEntity next = FindLinked(side); next != null; next = next.FindLinked(side))
            _group.Add(next);
    }

    private BrassTunnelBlockEntity FindLinked(Direction side)
    {
        BlockPos pos = Pos.Relative(side);
        return HasFlaps && Level.HasChunkAt(pos) &&
               Level.GetBlockEntity(pos) is BrassTunnelBlockEntity { HasFlaps: true } tunnel &&
               TunnelBlock.IsTunnel(tunnel.State) && tunnel.Axis == Axis
            ? tunnel
            : null;
    }

    private void MarkChanged()
    {
        if (Level.IsClientSide)
            return;
        SetChanged();
        this.Sync();
    }

    void IGoggleInfo.AddGoggleInfo(InfoText text)
    {
        FindGroup();
        foreach (BrassTunnelBlockEntity tunnel in _group)
        {
            if (tunnel.Held.IsEmpty())
                continue;
            if (text.Lines.Count == 0)
                text.Add().Tell(InfoPrefix + "contains");
            text.Add().Tell(InfoPrefix + "contains_entry", InfoColour.Grey, tunnel.Held.GetHoverName(),
                tunnel.Held.GetCount().ToString(CultureInfo.InvariantCulture));
        }

        if (text.Lines.Count != 0)
            text.Add().Tell(InfoPrefix + "retrieve", InfoColour.DarkGrey);
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        Read(tag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        base.ToClientTag(tag);
        Write(tag);
        return ClientTag.Fit(tag);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Read(tag);
        _enteredFrom = tag.Contains(EnteredTag) ? Direction.From3DDataValue(tag.GetByte(EnteredTag)) : null;
        _wait = tag.GetInt(WaitTag);
        _distributor.Turn = tag.GetInt(TurnTag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        Write(tag);
        if (_enteredFrom != null)
            tag.PutByte(EnteredTag, (byte)_enteredFrom.Data3D);
        tag.PutInt(WaitTag, _wait);
        tag.PutInt(TurnTag, _distributor.Turn);
        return tag;
    }

    private void Read(CompoundTag tag)
    {
        foreach (ItemFilter filter in _filters)
            filter.Load(tag);
        Mode = TunnelMode.Get(tag.GetInt(ModeTag));
        Held = tag.Contains(HeldTag) ? new ItemInstance(tag.GetCompound(HeldTag)) : ItemInstance.Empty;
        _isReleasing = tag.GetBoolean(ReleasingTag);
    }

    private void Write(CompoundTag tag)
    {
        foreach (ItemFilter filter in _filters)
            filter.Save(tag);
        tag.PutInt(ModeTag, Mode.Id);
        if (!Held.IsEmpty())
            tag.Put(HeldTag, Held.Save(new CompoundTag()));
        tag.PutBoolean(ReleasingTag, _isReleasing);
    }
}
