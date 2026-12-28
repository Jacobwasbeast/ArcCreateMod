using System;
using ArcCreate.Advancements;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Fluids.Pipes;

public sealed class PumpBlockEntity : KineticBlockEntity, IPipe
{
    private readonly PipeFlow _flow;
    private readonly PipeStreams _streams = new();
    private bool _isFrontDue;
    private bool _isBackDue;

    public PumpBlockEntity()
    {
        _flow = new PipeFlow(this, RequestSync);
    }

    PipeFlow IPipe.Flow => _flow;

    private Direction Front => FacingKineticBlock.FacingOf(GetState());

    public override ulong GetType() => CreateMod.PumpType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new PumpBlockEntity();
        Clone(copy);
        return copy;
    }

    internal bool PullsOn(Direction side) => side != Front;

    internal void ScheduleSide(Direction side)
    {
        if (side.Axis != Front.Axis)
            return;
        if (side == Front)
            _isFrontDue = true;
        else
            _isBackDue = true;
        _flow.Reset();
    }

    protected override void OnSpeedChanged(float before)
    {
        base.OnSpeedChanged(before);
        if (Level.IsClientSide || Math.Abs(before) == Math.Abs(Speed))
            return;
        if (Speed != 0.0f)
            CopperAdvancements.Pump.AwardTo(this);
        Repressurize();
    }

    internal void Repressurize()
    {
        Direction front = Front;
        PipePropagator.Rebuild(Level, Pos.Relative(front));
        PipePropagator.Rebuild(Level, Pos.Relative(front.GetOpposite()));
        ScheduleSide(front);
        ScheduleSide(front.GetOpposite());
    }

    protected override void TickClient() => _streams.Tick(Level, Pos);

    protected override void TickServer()
    {
        base.TickServer();
        if (IsRemoved())
            return;
        _flow.Tick();
        if (IsRemoved())
            return;
        float pressure = Math.Abs(Speed);
        foreach (PipeConnection side in _flow.Sides)
            if (side != null)
                side.SetPressure(PullsOn(side.Side) ? pressure : 0.0f, PullsOn(side.Side) ? 0.0f : pressure);
        if (_isBackDue)
        {
            _isBackDue = false;
            Press(Front.GetOpposite());
        }

        if (!_isFrontDue)
            return;
        _isFrontDue = false;
        Press(Front);
    }

    private void Press(Direction side)
    {
        if (Speed == 0.0f)
            return;
        bool pulls = PullsOn(side);
        if (!pulls)
            PipePropagator.ResetNetworks(_flow, side.GetOpposite());
        new PressureMap(Level, Pos, side, pulls).Apply(Math.Abs(Speed));
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        _streams.Load(tag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        base.ToClientTag(tag);
        _flow.SaveShown(tag);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _flow.Load(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        _flow.Save(tag);
        return tag;
    }
}
