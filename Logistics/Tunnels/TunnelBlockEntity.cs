using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcCreate.Belts;
using ArcCreate.Logistics.Filters;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Logistics.Tunnels;

public class TunnelBlockEntity : BlockEntity, ITickable, IBlockEntityClientSerializable
{
    private const string FlapsTag = "Flaps";
    private const int Sides = 4;
    private const int FlapEvent = 1;

    private readonly FlapSwing[] _flaps = new FlapSwing[Sides];

    protected bool HasFlaps
    {
        get
        {
            foreach (FlapSwing flap in _flaps)
                if (flap != null)
                    return true;
            return false;
        }
    }

    protected BlockState State => Level.GetBlockState(Pos);

    public override ulong GetType() => CreateMod.TunnelType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new TunnelBlockEntity();
        Clone(copy);
        return copy;
    }

    internal FlapSwing FindFlap(Direction side) => _flaps[side.Data2D];

    internal virtual void FindSides()
    {
        BlockState state = State;
        bool changed = false;
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
            changed |= SetFlap(side.Data2D,
                TunnelBlock.IsOpen(state, side) && !TunnelBlock.IsJoined(Level, Pos, side));
        if (!changed)
            return;
        SetChanged();
        this.Sync();
    }

    internal virtual ItemFilter FindFilter(Direction side) => null;

    internal virtual TunnelPass Enter(BeltBlockEntity belt, BeltItem item)
    {
        BlockState state = State;
        if (item.Stack.GetCount() < 2 || !TunnelBlock.IsTunnel(state) || !TunnelBlock.ShapeOf(state).IsJunction ||
            TunnelBlock.AxisOf(state) != belt.MovementFacing.Axis)
            return TunnelPass.Through;
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
            if (side.Axis != belt.MovementFacing.Axis && FindFlap(side) != null && !Divide(belt, item, side))
                return TunnelPass.Blocked;
        return TunnelPass.Through;
    }

    internal void Flap(Direction side, bool inward)
    {
        if (!Level.IsClientSide && FindFlap(side) != null)
            Level.BlockEvent(Pos, State.GetBlock(), FlapEvent, side.Data2D << 1 | (inward ? 1 : 0));
    }

    public override void Tick()
    {
        if (!Level.IsClientSide)
            return;
        foreach (FlapSwing flap in _flaps)
            flap?.Tick();
    }

    public override bool TriggerEvent(int id, int param)
    {
        if (id != FlapEvent)
            return base.TriggerEvent(id, param);
        _flaps[param >> 1]?.Push((param & 1) != 0);
        return true;
    }

    public virtual void FromClientTag(CompoundTag tag) => LoadFlaps(tag);

    public virtual CompoundTag ToClientTag(CompoundTag tag)
    {
        SaveFlaps(tag);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        LoadFlaps(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        SaveFlaps(tag);
        return tag;
    }

    private bool Divide(BeltBlockEntity belt, BeltItem item, Direction side)
    {
        BlockPos beside = Pos.Below().Relative(side);
        if (!Level.HasChunkAt(beside))
            return false;
        if (Level.GetBlockEntity(beside) is not IBeltTarget target || !target.AcceptsFrom(side))
            return true;
        if (target.CountRoom(item.Stack, side) == 0)
            return false;
        if (Level.IsClientSide || item.Stack.GetCount() < 2)
            return true;
        target.Receive(new BeltItem(item.Stack.Split(1), Level.Random), side);
        Flap(side, false);
        belt.MarkItemsChanged();
        return true;
    }

    private bool SetFlap(int index, bool isShown)
    {
        if (_flaps[index] != null == isShown)
            return false;
        _flaps[index] = isShown ? new FlapSwing() : null;
        return true;
    }

    private void LoadFlaps(CompoundTag tag)
    {
        int shown = tag.GetByte(FlapsTag);
        for (int i = 0; i < Sides; i++)
            SetFlap(i, (shown & 1 << i) != 0);
    }

    private void SaveFlaps(CompoundTag tag)
    {
        int shown = 0;
        for (int i = 0; i < Sides; i++)
            if (_flaps[i] != null)
                shown |= 1 << i;
        tag.PutByte(FlapsTag, (byte)shown);
    }
}
