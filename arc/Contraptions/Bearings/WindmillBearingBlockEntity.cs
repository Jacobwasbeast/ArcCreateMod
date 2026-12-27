using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Bearings;

public sealed class WindmillBearingBlockEntity : BearingBlockEntity
{
    private const string LastGeneratedTag = "LastGenerated";
    private const string ReversedTag = "ScrollValue";
    private const int SailsPerSpeed = 8;
    private const int FastestSpeed = 16;

    private float _lastGenerated;
    private bool _isReversed;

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
            return _isReversed ? -speed : speed;
        }
    }

    public override ulong GetType() => CreateContraptions.WindmillBearingType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new WindmillBearingBlockEntity();
        Clone(copy);
        copy._isReversed = _isReversed;
        return copy;
    }

    protected override bool PlacesWhenStopped(bool isReturned) => true;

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
        _isReversed = tag.GetInt(ReversedTag) != 0;
    }

    private void SaveDetails(CompoundTag tag)
    {
        tag.PutFloat(LastGeneratedTag, _lastGenerated);
        tag.PutInt(ReversedTag, _isReversed ? 1 : 0);
    }
}
