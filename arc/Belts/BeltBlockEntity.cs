using System;
using System.Collections.Generic;
using ArcCreate.Fans;
using ArcCreate.Fans.Treatments;
using ArcCreate.Kinetics;
using ArcCreate.Worlds;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;

namespace ArcCreate.Belts;

public sealed class BeltBlockEntity : KineticBlockEntity, IBeltTarget, IAirTarget, IItemCarrier
{
    private const string IndexTag = "Index";
    private const string LengthTag = "Length";
    private const string ColorTag = "Dye";
    private const string InventoryTag = "Inventory";
    private const float SpeedPerBlock = 480.0f;

    private readonly BeltItems _items;
    private readonly BeltRiders _riders;
    private readonly BeltSegmentContainer _container;
    private BeltPath _path;

    public BeltBlockEntity()
    {
        _items = new BeltItems(this);
        _riders = new BeltRiders(this);
        _container = new BeltSegmentContainer(this);
    }

    internal int Index { get; private set; }
    internal int Length { get; private set; }
    internal DyeColor Color { get; private set; }
    internal BeltItems Items => _items;
    internal BeltRiders Riders => _riders;
    internal IWorldlyContainer Container => _container;
    internal BeltPath Path
    {
        get => _path ??= new BeltPath(GetState());
        set => _path = value;
    }

    internal bool IsLinked => Length > 0;
    internal bool IsController => IsLinked && Index == 0;
    internal BeltBlockEntity Controller => IsController ? this : FindSegment(0);
    internal Direction MovementFacing => MoveSpeed < 0.0f ? Path.Facing.GetOpposite() : Path.Facing;

    internal float MoveSpeed
    {
        get
        {
            float speed = Speed / SpeedPerBlock;
            return Path.IsPositive == Path.AlongX ? -speed : speed;
        }
    }

    public override ulong GetType() => CreateMod.BeltType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new BeltBlockEntity();
        Clone(copy);
        return copy;
    }

    internal BlockPos GetSegmentPos(int index) => Pos + Path.Step.Multiply(index - Index);

    internal BeltBlockEntity FindSegment(int index)
    {
        if (!IsLinked)
            return null;
        BlockPos pos = GetSegmentPos(index);
        return Level.HasChunkAt(pos) && Level.GetBlockEntity(pos) is BeltBlockEntity belt && belt.Index == index &&
               belt.Length == Length
            ? belt
            : null;
    }

    internal void Link(int index, int length)
    {
        Index = index;
        Length = length;
        ScheduleConnect();
        RequestSync();
        MarkUnsaved();
    }

    internal void Unlink()
    {
        if (IsController)
            _items.EjectAll();
        Length = 0;
    }

    internal bool Dye(DyeColor color)
    {
        if (Color == color)
            return false;
        for (int i = 0; i < Length; i++)
            if (FindSegment(i) is { } segment)
                segment.Paint(color);
        return true;
    }

    bool IAirTarget.Treat(AirTreatment treatment) => Controller?.Items.Treat(Index, treatment) == true;

    bool IItemCarrier.HasCentred(float reach, Predicate<ItemInstance> accepts)
    {
        return Controller?.Items.HasNear(Index + 0.5f, reach, accepts) ?? false;
    }

    ItemInstance IItemCarrier.TakeCentred(Predicate<ItemInstance> accepts)
    {
        return Controller?.Items.TakeOne(Index + 0.5f, accepts) ?? ItemInstance.Empty;
    }

    internal void MarkItemsChanged()
    {
        if (Level.IsClientSide)
            return;
        RequestSync();
        MarkUnsaved();
    }

    public bool CarriesFunnels => Path.Slope.Carries;

    public bool AcceptsFrom(Direction movement)
    {
        return Path.Slope.Carries && Speed != 0.0f && MovementFacing != movement.GetOpposite();
    }

    public bool CanReceive(Direction movement)
    {
        return AcceptsFrom(movement) && Controller is { } belt &&
               (BeltTunnels.FindDistributor(this, Index)?.CanTake ?? belt.Items.CanInsert(Index, movement));
    }

    public int CountRoom(ItemInstance stack, Direction movement)
    {
        return CanReceive(movement) &&
               (BeltTunnels.FindDistributor(this, Index)?.Accepts(stack, movement.GetOpposite()) ?? true)
            ? stack.GetCount()
            : 0;
    }

    public void Receive(BeltItem item, Direction movement)
    {
        if (CountRoom(item.Stack, movement) == 0)
            return;
        BeltTunnels.Find(this, Index)?.Flap(movement.GetOpposite(), true);
        BeltItem taken = item.TakeOver();
        if (BeltTunnels.FindDistributor(this, Index) is { } tunnel)
            tunnel.Hold(taken.Stack, movement.GetOpposite());
        else
            Controller.Items.Insert(Index, movement, taken);
    }

    internal override float GetLinkRatio(KineticBlockEntity other)
    {
        return other is BeltBlockEntity belt && IsLinked && belt.Length == Length &&
               Math.Abs(belt.Index - Index) == 1 && belt.Pos == GetSegmentPos(belt.Index)
            ? 1.0f
            : 0.0f;
    }

    internal override void AddFarNeighbours(List<BlockPos> neighbours)
    {
        if (!Path.Slope.IsDiagonal)
            return;
        neighbours.Add(Pos + Path.Step);
        neighbours.Add(Pos - Path.Step);
    }

    protected override void TickServer()
    {
        if (!IsLinked && !BeltChain.Link(Level, Pos))
            return;
        base.TickServer();
        if (!IsRemoved())
            TickController();
    }

    protected override void TickClient() => TickController();

    private void TickController()
    {
        if (!IsController)
            return;
        _items.Tick();
        _riders.Tick();
    }

    private void Paint(DyeColor color)
    {
        Color = color;
        RequestSync();
        MarkUnsaved();
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        ReadBelt(tag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        base.ToClientTag(tag);
        WriteBelt(tag);
        return ClientTag.Fit(tag);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        ReadBelt(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        WriteBelt(tag);
        return tag;
    }

    private void ReadBelt(CompoundTag tag)
    {
        Index = tag.GetInt(IndexTag);
        Length = tag.GetInt(LengthTag);
        Color = tag.Contains(ColorTag) ? DyeColor.ByBlockData[tag.GetByte(ColorTag)] : null;
        if (IsController)
            _items.Load(tag.GetCompound(InventoryTag));
    }

    private void WriteBelt(CompoundTag tag)
    {
        tag.PutInt(IndexTag, Index);
        tag.PutInt(LengthTag, Length);
        if (Color != null)
            tag.PutByte(ColorTag, (byte)Color.BlockData);
        if (IsController)
            tag.Put(InventoryTag, _items.Save());
    }
}
