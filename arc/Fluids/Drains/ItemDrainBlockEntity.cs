using System;
using Arc.Api.BlockEntities;
using Arc.Api.Transfer;
using Arc.Api.Util;
using ArcCreate.Advancements;
using ArcCreate.Belts;
using ArcCreate.Equipment.Goggles.Info;
using ArcCreate.Processing;
using ArcCreate.Worlds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Fluids.Drains;

public sealed class ItemDrainBlockEntity : BlockEntity, IBlockEntityClientSerializable, ITickable, IGoggleInfo,
    IBeltTarget, IFluidMachine
{
    private const string CellTag = "Tank";
    private const string TicksTag = "ProcessingTicks";
    private const string ItemTag = "HeldItem";
    private const long Capacity = FluidConstants.Bucket * 3 / 2;
    private const int Cycle = 20;
    private const int Emptied = 5;
    private const float Pace = 1.0f / 8.0f;
    private const float Middle = 0.5f;
    private const float End = 1.0f;
    private const double EjectReach = 0.75;
    private const double EjectHeight = 14.0 / 16.0;
    private const double EjectLift = 1.0 / 8.0;

    private readonly EasedLevel _shown = new();
    private bool _changed;

    public ItemDrainBlockEntity()
    {
        Cell = new FluidCell(Capacity, () => _changed = true);
        Storage = new DrainOnly(Cell);
    }

    public FluidCell Cell { get; }
    internal IStorage<FluidVariant> Storage { get; }
    internal BeltItem Item { get; private set; }
    internal EmptiedItem Contents { get; private set; }
    internal int Ticks { get; private set; }

    public override ulong GetType() => CreateMod.ItemDrainType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new ItemDrainBlockEntity();
        Clone(copy);
        return copy;
    }

    internal float GetShown(float partialTicks) => _shown.Get(partialTicks);

    public bool CarriesFunnels => true;

    public bool AcceptsFrom(Direction movement) => movement.Axis != DirectionAxis.Y;

    public bool CanReceive(Direction movement) => Item == null && AcceptsFrom(movement);

    public int CountRoom(ItemInstance stack, Direction movement)
    {
        if (!CanReceive(movement))
            return 0;
        return EmptiedItem.Of(stack) == null ? stack.GetCount() : 1;
    }

    public void Receive(BeltItem item, Direction movement)
    {
        BeltItem taken;
        if (item.Stack.GetCount() > 1 && EmptiedItem.Of(item.Stack) != null)
            taken = item.MakeResult(item.Stack.Split(1), Level.Random);
        else
            taken = item.TakeOver();
        taken.Place(0, movement, 0.0f);
        SetItem(taken);
        _changed = true;
    }

    internal void Catch(Entity loose)
    {
        Direction movement = Math.Abs(loose.Xd) > Math.Abs(loose.Zd)
            ? loose.Xd > 0.0 ? Direction.East : Direction.West
            : loose.Zd < 0.0 ? Direction.North : Direction.South;
        LandedItems.Catch(this, loose, movement, Pos, LandedItems.RestingHeight);
    }

    internal void GiveItem(Player player)
    {
        if (Item == null)
            return;
        player.Inventory.PlaceItemBackInInventory(Level, Item.Stack);
        Clear();
    }

    internal void DropItem()
    {
        if (Item != null)
            Block.PopResource(Level, Pos, Item.Stack);
        SetItem(null);
    }

    public override void Tick()
    {
        if (Level.IsClientSide)
            _shown.Tick();
        if (Item == null)
            Ticks = 0;
        else if (Ticks > 0)
            Process();
        else if (!Level.IsClientSide || Item.Position != Middle || Contents == null)
            Move();
        if (!_changed || Level.IsClientSide)
            return;
        _changed = false;
        Level.BlockEntityChanged(Pos, this);
        Level.UpdateNeighbourForOutputSignal(Pos, Level.GetBlockState(Pos).GetBlock());
        this.Sync();
    }

    private void Process()
    {
        Item.Remember();
        if (Level.IsClientSide)
        {
            if (Ticks < Cycle)
                Ticks--;
            return;
        }

        bool waited = Ticks == Cycle;
        Ticks--;
        if (Ticks >= Emptied)
        {
            if (Contents == null)
                Ticks = 0;
            else if (Cell.SimulateInsert(Contents.Fluid, Contents.Amount) != Contents.Amount)
                Ticks = Cycle;
            else if (Ticks == Emptied)
                Empty();
        }

        _changed |= waited != (Ticks == Cycle);
    }

    private void Empty()
    {
        using (Transaction transaction = Transaction.OpenOuter())
        {
            Cell.Insert(Contents.Fluid, Contents.Amount, transaction);
            transaction.Commit();
        }

        CopperAdvancements.Drain.AwardTo(this);
        ItemInstance rest = Contents.Rest;
        if (rest.IsEmpty())
        {
            Clear();
            return;
        }

        SetItem(Item.MakeResult(rest, Level.Random));
        _changed = true;
    }

    private void Move()
    {
        Item.Remember();
        Item.Move(Pace);
        if (Item.Position > End)
        {
            Item.StopAt(End);
            if (!Level.IsClientSide)
                PassOn();
        }
        else if (Item.LastPosition < Middle && Item.Position >= Middle && Contents != null)
        {
            Item.StopAt(Middle);
            if (Level.IsClientSide)
                return;
            Ticks = Cycle;
            _changed = true;
        }
    }

    private void PassOn()
    {
        Direction movement = Item.InsertedFrom;
        if (BeltFunnels.FindTaker(Level, Pos.Above(), movement.GetOpposite()) is { } funnel)
        {
            if (!funnel.Insert(Item.Stack))
                return;
            if (Item.Stack.IsEmpty())
                SetItem(null);
            _changed = true;
            return;
        }

        BeltEnd end = BeltEnd.Find(Level, Pos.Relative(movement), movement);
        if (end.IsBlocked)
            return;
        if (end.Target == null)
        {
            Eject(movement);
            Clear();
            return;
        }

        if (!end.Target.CanReceive(movement))
            return;
        int before = Item.Stack.GetCount();
        end.Target.Receive(Item, movement);
        if (Item.Stack.GetCount() == before)
            return;
        if (Item.Stack.IsEmpty())
        {
            if (end.Target is ItemDrainBlockEntity)
                CopperAdvancements.ChainedDrain.AwardTo(this);
            SetItem(null);
        }

        _changed = true;
    }

    private void Eject(Direction movement)
    {
        var dropped = new ItemEntity(Level, Pos.X + 0.5 + movement.StepX * EjectReach, Pos.Y + EjectHeight,
            Pos.Z + 0.5 + movement.StepZ * EjectReach, Item.Stack)
        {
            Xd = movement.StepX * Pace,
            Yd = EjectLift,
            Zd = movement.StepZ * Pace,
            HurtMarked = true
        };
        dropped.SetDefaultPickUpDelay();
        Level.AddEntity(dropped);
    }

    private void Clear()
    {
        SetItem(null);
        _changed = true;
    }

    private void SetItem(BeltItem item)
    {
        Item = item;
        Contents = item == null ? null : EmptiedItem.Of(item.Stack);
    }

    void IGoggleInfo.AddGoggleInfo(InfoText text) => FluidInfo.Add(text, Cell);

    public void FromClientTag(CompoundTag tag)
    {
        Read(tag);
        _shown.Aim(Cell.Fill);
    }

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        Write(tag);
        return ClientTag.Fit(tag);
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

    private void Read(CompoundTag tag)
    {
        Cell.Load(tag.GetCompound(CellTag));
        Ticks = tag.GetInt(TicksTag);
        SetItem(tag.Contains(ItemTag) ? BeltItem.Load(tag.GetCompound(ItemTag)) : null);
    }

    private void Write(CompoundTag tag)
    {
        tag.Put(CellTag, Cell.Save());
        tag.PutInt(TicksTag, Ticks);
        if (Item != null)
            tag.Put(ItemTag, Item.Save());
    }
}
