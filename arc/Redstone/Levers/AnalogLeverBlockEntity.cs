using System;
using System.Globalization;
using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcCreate.Equipment.Goggles.Info;
using ArcCreate.Fluids;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Nbt;

namespace ArcCreate.Redstone.Levers;

public sealed class AnalogLeverBlockEntity : BlockEntity, ITickable, IBlockEntityClientSerializable, IGoggleInfo
{
    internal const int Strongest = 15;
    private const int OutputDelay = 15;
    private const float Ease = 0.2f;
    private const string StrengthTag = "State";
    private const string DelayTag = "ChangeTimer";

    private readonly EasedLevel _shown = new(Ease);
    private int _delay;

    internal int Strength { get; private set; }

    public override ulong GetType() => CreateRedstone.AnalogLeverType.GetGameType();

    internal float GetShown(float partialTicks) => _shown.Get(partialTicks);

    internal void Pull(bool isBack)
    {
        int pulled = Math.Clamp(Strength + (isBack ? -1 : 1), 0, Strongest);
        if (pulled == Strength)
            return;
        Strength = pulled;
        _delay = OutputDelay;
        Level.BlockEntityChanged(Pos, this);
        this.Sync();
    }

    public override void Tick()
    {
        if (_delay > 0 && --_delay == 0)
            CreateRedstone.AnalogLever.ShowStrength(Level, Pos);
        if (Level.IsClientSide)
            _shown.Tick();
    }

    public override BlockEntity Clone()
    {
        var copy = new AnalogLeverBlockEntity { Strength = Strength, _delay = _delay };
        Clone(copy);
        return copy;
    }

    void IGoggleInfo.AddGoggleInfo(InfoText text)
    {
        text.Add().Tell("create.tooltip.analogStrength", InfoColour.White,
            Strength.ToString(CultureInfo.InvariantCulture));
    }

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
        Strength = tag.GetInt(StrengthTag);
        _delay = tag.GetInt(DelayTag);
        _shown.Aim(Strength);
    }

    private void Write(CompoundTag tag)
    {
        tag.PutInt(StrengthTag, Strength);
        tag.PutInt(DelayTag, _delay);
    }
}
