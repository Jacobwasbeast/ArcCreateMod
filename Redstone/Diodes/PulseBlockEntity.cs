using System;
using Arc.Api.Util;
using ArcCreate.Decoration;
using ArcCreate.Logistics.Filters;
using ArcCreate.Settings;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Redstone.Diodes;

public abstract class PulseBlockEntity : BlockEntity, ITickable, INumbered
{
    protected const int ShortestDelay = 2;
    private const int StepsPerUnit = 60;
    private const float SlotHeight = 2.6f;
    private const string ElapsedTag = "State";
    private const int DarkInk = unchecked((int)0xFF592424);

    private static readonly NumberRange s_range = new("create.logistics.redstone_interval", StepsPerUnit,
        new NumberUnit("create.generic.unit.ticks", "t", 1),
        new NumberUnit("create.generic.unit.seconds", "s", 20),
        new NumberUnit("create.generic.unit.minutes", "m", 1200))
    {
        Lowest = ShortestDelay, CopyKey = CopyKeys.Timing, Ink = DarkInk
    };

    private readonly NumberSetting _delay;

    private protected PulseBlockEntity(int delay)
    {
        _delay = new NumberSetting(s_range, delay);
    }

    NumberSetting INumbered.Number => _delay;

    bool INumbered.NeedsWrench => false;

    protected int Delay => _delay.Value;

    protected int Elapsed { get; set; }

    internal float Progress => Math.Clamp(Elapsed, 0, Delay) / (float)Delay;

    protected abstract PulseBlockEntity Create();

    protected abstract void Advance(PulseBlock block, BlockState state);

    public override void Tick()
    {
        BlockState state = Level.GetBlockState(Pos);
        if (state.GetBlock() is PulseBlock block)
            Advance(block, state);
    }

    public override BlockEntity Clone()
    {
        PulseBlockEntity copy = Create();
        Clone(copy);
        copy._delay.Set(Delay);
        copy.Elapsed = Elapsed;
        return copy;
    }

    FilterSlot? INumbered.FindNumberSlot(Direction side)
    {
        BlockState state = Level.GetBlockState(Pos);
        if (side != Direction.UP || state.GetBlock() is not PulseBlock)
            return null;
        return FilterSlot.Centred(Direction.UP, SlotHeight, HorizontalBlock.FacingOf(state));
    }

    void INumbered.OnNumberChanged() => Elapsed = Math.Clamp(Elapsed, 0, Delay);

    public void FromClientTag(CompoundTag tag) => Read(tag);

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        Write(tag);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Read(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        Write(tag);
        return base.Save(tag);
    }

    private void Read(CompoundTag tag)
    {
        _delay.Load(tag);
        Elapsed = tag.GetInt(ElapsedTag);
    }

    private void Write(CompoundTag tag)
    {
        _delay.Save(tag);
        tag.PutInt(ElapsedTag, Elapsed);
    }
}
