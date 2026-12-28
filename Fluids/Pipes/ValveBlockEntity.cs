using System;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Nbt;

namespace ArcCreate.Fluids.Pipes;

public sealed class ValveBlockEntity : KineticBlockEntity, IPipe
{
    private const string PointerTag = "Pointer";
    private const float SpeedForOneTick = 320.0f;

    private readonly PipeFlow _flow;
    private readonly PipeStreams _streams = new();
    private float _pointer;
    private float _lastPointer;

    public ValveBlockEntity()
    {
        _flow = new PipeFlow(this, RequestSync, fluid => GetState().GetValue(ValveBlock.Enabled));
    }

    PipeFlow IPipe.Flow => _flow;

    public override ulong GetType() => CreateMod.ValveType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new ValveBlockEntity();
        Clone(copy);
        return copy;
    }

    internal float GetPointer(float partialTicks) => _lastPointer + (_pointer - _lastPointer) * partialTicks;

    protected override void TickClient()
    {
        Turn();
        _streams.Tick(Level, Pos);
    }

    protected override void TickServer()
    {
        base.TickServer();
        if (IsRemoved())
            return;
        Turn();
        if (_pointer != _lastPointer)
            MarkUnsaved();
        BlockState state = GetState();
        bool isOpen = state.GetValue(ValveBlock.Enabled);
        if (isOpen ? _pointer == 0.0f : _pointer == 1.0f)
        {
            Level.SetBlock(Pos, state.SetValue(ValveBlock.Enabled, !isOpen), Block.UpdateAll, false);
            PipePropagator.Schedule(Level, Pos, state.GetBlock());
        }

        _flow.Tick();
    }

    private void Turn()
    {
        _lastPointer = _pointer;
        _pointer = Math.Clamp(_pointer + Speed / SpeedForOneTick, 0.0f, 1.0f);
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        _streams.Load(tag);
        _pointer = _lastPointer = tag.GetFloat(PointerTag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        base.ToClientTag(tag);
        _flow.SaveShown(tag);
        tag.PutFloat(PointerTag, _pointer);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _flow.Load(tag);
        _pointer = _lastPointer = tag.GetFloat(PointerTag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        _flow.Save(tag);
        tag.PutFloat(PointerTag, _pointer);
        return tag;
    }
}
