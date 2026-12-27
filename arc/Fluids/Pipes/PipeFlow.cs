using System;
using Arc.Api.Transfer;
using ArcCreate.Advancements;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Fluids.Pipes;

internal sealed class PipeFlow
{
    private const string PipeTag = "Pipe";

    private readonly BlockEntity _owner;
    private readonly Action _sync;
    private readonly Predicate<FluidVariant> _letsIn;
    private readonly bool _hasWindow;
    private readonly ShownFlow[] _shown = new ShownFlow[Direction.Values.Count];
    private FlowPhase _phase;
    private bool _isReady;
    private bool _isUnloaded;

    internal PipeFlow(BlockEntity owner, Action sync, Predicate<FluidVariant> letsIn = null, bool hasWindow = false)
    {
        _owner = owner;
        _sync = sync;
        _letsIn = letsIn;
        _hasWindow = hasWindow;
    }

    internal PipeConnection[] Sides { get; } = new PipeConnection[Direction.Values.Count];
    internal Level Level => _owner.Level;
    internal BlockPos Pos => _owner.Pos;
    internal bool IsGone => _isUnloaded || _owner.IsRemoved();

    internal bool IsActive
    {
        get
        {
            foreach (PipeConnection side in Sides)
                if (side != null && side.IsActive)
                    return true;
            return false;
        }
    }

    internal bool IsFlowing
    {
        get
        {
            foreach (PipeConnection side in Sides)
                if (side is { Stream: not null })
                    return true;
            return false;
        }
    }

    internal bool HasPressure
    {
        get
        {
            foreach (PipeConnection side in Sides)
                if (side != null && side.HasPressure)
                    return true;
            return false;
        }
    }

    internal void AwardBuilder(Advancement advancement) => advancement.AwardTo(_owner);

    internal bool LetsIn(FluidVariant fluid) => _letsIn == null || _letsIn(fluid);

    internal void Unload() => _isUnloaded = true;

    internal void MarkUnsaved() => Level.BlockEntityChanged(Pos, _owner);

    internal PipeConnection At(Direction side)
    {
        Prepare();
        return Sides[side.Data3D];
    }

    internal void AddPressure(Direction side, bool inbound, float pressure)
    {
        if (At(side) is not { } connection)
            return;
        connection.AddPressure(inbound, pressure);
        MarkUnsaved();
    }

    internal void Reset()
    {
        Connect();
        _phase = FlowPhase.AwaitingPumps;
        foreach (PipeConnection side in Sides)
            side?.Reset();
        MarkUnsaved();
    }

    internal void Tick()
    {
        Prepare();
        if (_phase == FlowPhase.AwaitingPumps)
        {
            _phase = FlowPhase.TurningStreams;
            return;
        }

        if (!IsActive)
        {
            _phase = FlowPhase.Flowing;
            Show();
            return;
        }

        bool changed = false;
        foreach (PipeConnection side in Sides)
            if (side != null)
            {
                changed |= side.TurnStream();
                side.FindEnd();
            }

        if (_phase == FlowPhase.TurningStreams)
            _phase = FlowPhase.Flowing;
        else if (!Flow(ref changed))
            return;
        if (changed)
            MarkUnsaved();
        Show();
    }

    private bool Flow(ref bool changed)
    {
        FluidVariant inside = FluidVariant.Blank;
        PipeConnection only = null;
        foreach (PipeConnection side in Sides)
        {
            FluidVariant arriving = side == null ? FluidVariant.Blank : side.Arriving;
            if (arriving.IsBlank)
                continue;
            if (inside.IsBlank)
            {
                inside = arriving;
                only = side;
                continue;
            }

            if (!inside.Equals(arriving))
            {
                AwardBuilder(CopperAdvancements.CrossStreams);
                FluidReactions.Collide(Level, Pos, inside, arriving);
                return false;
            }

            only = null;
        }

        foreach (PipeConnection side in Sides)
            if (side != null)
                changed |= side.Flow(side == only ? FluidVariant.Blank : inside);
        foreach (PipeConnection side in Sides)
            side?.Advance();
        return true;
    }

    private void Show()
    {
        bool changed = false;
        foreach (Direction side in Direction.Values)
        {
            PipeStream stream = IsShown(Sides[side.Data3D]) ? Sides[side.Data3D].Stream : null;
            if (_shown[side.Data3D].Matches(stream))
                continue;
            _shown[side.Data3D] = new ShownFlow(stream);
            changed = true;
        }

        if (changed)
            _sync();
    }

    private bool IsShown(PipeConnection side) => side?.Stream != null && (_hasWindow || side.IsSpilling);

    private void Prepare()
    {
        if (!_isReady)
            Connect();
    }

    private void Connect()
    {
        _isReady = true;
        BlockState state = Level.GetBlockState(Pos);
        foreach (Direction side in Direction.Values)
            Sides[side.Data3D] = state.GetBlock() is IPipeBlock block && block.IsOpenAt(state, side)
                ? Sides[side.Data3D] ?? new PipeConnection(this, side)
                : null;
    }

    internal void SaveShown(CompoundTag tag)
    {
        var streams = new ListTag();
        foreach (PipeConnection side in Sides)
            if (IsShown(side))
                streams.Add(ShownStream.Save(side));
        tag.Put(ShownStream.ListName, streams);
    }

    internal void Adopt(CompoundTag tag)
    {
        Load(tag);
        Connect();
    }

    internal void Load(CompoundTag tag)
    {
        CompoundTag pipe = tag.GetCompound(PipeTag);
        foreach (Direction side in Direction.Values)
        {
            Sides[side.Data3D] = null;
            if (!pipe.Contains(side.Name))
                continue;
            Sides[side.Data3D] = new PipeConnection(this, side);
            Sides[side.Data3D].Load(pipe.GetCompound(side.Name));
            _isReady = true;
        }
    }

    internal void Save(CompoundTag tag)
    {
        var pipe = new CompoundTag();
        foreach (PipeConnection side in Sides)
            if (side != null)
                pipe.Put(side.Side.Name, side.Save());
        tag.Put(PipeTag, pipe);
    }
}
