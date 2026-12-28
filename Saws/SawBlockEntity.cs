using System;
using ArcCreate.Belts;
using ArcCreate.Breaking;
using ArcCreate.Kinetics;
using ArcCreate.Logistics.Filters;
using ArcCreate.Worlds;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Saws;

public sealed class SawBlockEntity : BreakingBlockEntity, IBeltTarget, IFiltered
{
    private const string FilterTag = "Filter";
    private const float ThrowSlowdown = 20.0f;

    public SawBlockEntity()
    {
        Table = new SawTable(this);
    }

    internal SawTable Table { get; }
    internal ItemFilter Filter { get; } = new(FilterTag);
    internal bool CanProcess => FacingKineticBlock.FacingOf(GetState()) == Direction.UP;

    internal Direction Movement
    {
        get
        {
            bool isForward = Speed >= 0.0f;
            if (SawBlock.IsAlongFirst(GetState()))
                return isForward ? Direction.North : Direction.South;
            return isForward ? Direction.East : Direction.West;
        }
    }

    protected override bool IsBreaking => SawBlock.IsHorizontal(GetState());
    protected override BlockPos Target => Pos.Relative(FacingKineticBlock.FacingOf(GetState()));

    public override ulong GetType() => CreateMachines.SawType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new SawBlockEntity();
        Clone(copy);
        return copy;
    }

    internal void MarkChanged()
    {
        RequestSync();
        MarkUnsaved();
    }

    FilterSlot? IFiltered.FindFilterSlot(Direction side) => SawFilterSlots.Find(GetState(), side);

    ItemFilter IFiltered.FindFilter(Direction side) => Filter;

    void IFiltered.OnFilterChanged()
    {
    }

    public bool CarriesFunnels => CanProcess;

    public bool AcceptsFrom(Direction movement) => CanProcess;

    public bool CanReceive(Direction movement) => CanProcess && Table.Inventory.IsEmpty();

    public int CountRoom(ItemInstance stack, Direction movement) => CanProcess ? Table.Inventory.CountRoom(stack) : 0;

    public void Receive(BeltItem item, Direction movement)
    {
        if (CanProcess)
            Table.Inventory.Insert(item.Stack);
    }

    internal void Catch(Entity loose)
    {
        if (Speed != 0.0f)
            LandedItems.Catch(this, loose, Direction.Down, Pos, LandedItems.RestingHeight);
    }

    protected override bool CanBreak(BlockPos pos, BlockState state, float hardness)
    {
        return base.CanBreak(pos, state, hardness) && SawRules.CanSaw(state);
    }

    protected override void Break(BlockPos pos, BlockState state)
    {
        base.Break(pos, state);
        TreeCutter.Find(Level, pos, state).Cut(Level, (at, drop) => Throw(at, drop, pos));
    }

    private void Throw(BlockPos from, ItemInstance stack, BlockPos cut)
    {
        BlockPos away = from - cut;
        double speed = Math.Sqrt(away.X * away.X + away.Y * away.Y + away.Z * away.Z) / ThrowSlowdown;
        Direction facing = FacingKineticBlock.FacingOf(GetState());
        DroppedItems.Drop(Level, new Vec3(from.X + 0.5, from.Y + 0.5, from.Z + 0.5), stack,
            new Vec3(facing.StepX * speed, facing.StepY * speed, facing.StepZ * speed));
    }

    protected override void TickClient() => Table.Tick();

    protected override void TickServer()
    {
        base.TickServer();
        if (!IsRemoved())
            Table.Tick();
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        Filter.Load(tag);
        Table.Load(tag);
        Table.ShowCut(tag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        base.ToClientTag(tag);
        Filter.Save(tag);
        Table.Save(tag);
        Table.SaveCut(tag);
        return ClientTag.Fit(tag);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Filter.Load(tag);
        Table.Load(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        Filter.Save(tag);
        Table.Save(tag);
        return tag;
    }
}
