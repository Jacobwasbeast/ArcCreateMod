using ArcCreate.Kinetics;
using ConsolesForever.Nbt;

namespace ArcCreate.Gauges;

public abstract class GaugeBlockEntity : KineticBlockEntity
{
    private const string ValueTag = "Value";
    private const string ColourTag = "Color";
    private const float NeedleSpeed = 0.125f;
    private const float ShakeChance = 0.5f;

    private float _needle;
    private float _lastNeedle;

    internal float Target { get; private set; }
    internal int Colour { get; private set; }

    internal float GetNeedle(float partialTicks) => _lastNeedle + (_needle - _lastNeedle) * partialTicks;

    protected void Point(float target, int colour)
    {
        if (target == Target && colour == Colour)
            return;
        Target = target;
        Colour = colour;
        RequestSync();
        MarkUnsaved();
        Level.UpdateNeighbourForOutputSignal(Pos, GetState().GetBlock());
    }

    protected override void TickClient()
    {
        base.TickClient();
        _lastNeedle = _needle;
        _needle += (Target - _needle) * NeedleSpeed;
        if (_needle > 1.0f && Level.Random.NextFloat() < ShakeChance)
            _needle -= (_needle - 1.0f) * Level.Random.NextFloat();
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        LoadDial(tag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag) => SaveDial(base.ToClientTag(tag));

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        LoadDial(tag);
    }

    public override CompoundTag Save(CompoundTag tag) => SaveDial(base.Save(tag));

    private void LoadDial(CompoundTag tag)
    {
        Target = tag.GetFloat(ValueTag);
        Colour = tag.GetInt(ColourTag);
    }

    private CompoundTag SaveDial(CompoundTag tag)
    {
        tag.PutFloat(ValueTag, Target);
        tag.PutInt(ColourTag, Colour);
        return tag;
    }
}
