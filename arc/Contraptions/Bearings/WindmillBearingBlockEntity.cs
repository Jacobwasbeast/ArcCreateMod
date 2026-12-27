using ArcCreate.Settings;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Bearings;

public sealed class WindmillBearingBlockEntity : BearingBlockEntity
{
    private const string LastGeneratedTag = "LastGenerated";
    private const int SailsPerSpeed = 8;
    private const int FastestSpeed = 16;

    private static readonly NumberRange s_directions = new("create.contraptions.windmill.rotation_direction",
        new NumberOption("create.generic.clockwise", 3, 1),
        new NumberOption("create.generic.counter_clockwise", 4, 5));

    private float _lastGenerated;

    public WindmillBearingBlockEntity() : base(s_directions)
    {
    }

    protected override float TurningSpeed => GeneratedSpeed;
    protected override int FewestSails => SailsPerSpeed;
    protected override bool NeedsRotation => false;

    protected override float GeneratedSpeed
    {
        get
        {
            if (!IsRunning)
                return 0.0f;
            if (Moved?.Contraption is not BearingContraption contraption)
                return _lastGenerated;
            int speed = System.Math.Clamp(contraption.Sails / SailsPerSpeed, 1, FastestSpeed);
            return Choice == 0 ? speed : -speed;
        }
    }

    public override ulong GetType() => CreateContraptions.WindmillBearingType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new WindmillBearingBlockEntity();
        Clone(copy);
        CopyChoice(copy);
        return copy;
    }

    protected override bool PlacesWhenStopped(bool isReturned) => true;

    protected override void OnChoiceChanged()
    {
        if (IsRunning)
            UpdateGeneratedSpeed();
    }

    protected override void OnSpeedChanged(float before)
    {
        bool assembles = AssembleNextTick;
        base.OnSpeedChanged(before);
        AssembleNextTick = assembles;
        _lastGenerated = GeneratedSpeed;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        LoadDetails(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        SaveDetails(tag);
        return tag;
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        LoadDetails(tag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        base.ToClientTag(tag);
        SaveDetails(tag);
        return tag;
    }

    private void LoadDetails(CompoundTag tag)
    {
        _lastGenerated = tag.GetFloat(LastGeneratedTag);
    }

    private void SaveDetails(CompoundTag tag)
    {
        tag.PutFloat(LastGeneratedTag, _lastGenerated);
    }
}
