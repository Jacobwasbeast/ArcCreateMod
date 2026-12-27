using ArcCreate.Advancements;
using ArcCreate.Settings;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Bearings;

public sealed class WindmillBearingBlockEntity : BearingBlockEntity
{
    private const string ResumesTag = "QueueAssembly";
    private const string LastGeneratedTag = "LastGenerated";
    private const int FastestSpeed = 16;

    private float _lastGenerated;
    private bool _resumes;

    public WindmillBearingBlockEntity() : base(TurnDirections.Range)
    {
    }

    protected override float TurningSpeed => GeneratedSpeed;
    protected override int FewestSails => KineticSettings.FewestSails.Value;
    protected override bool NeedsRotation => false;

    protected override float GeneratedSpeed
    {
        get
        {
            if (!IsRunning)
                return 0.0f;
            if (Moved?.Contraption is not BearingContraption contraption)
                return _lastGenerated;
            int speed = System.Math.Clamp(contraption.Sails / KineticSettings.SailsPerSpeed.Value, 1, FastestSpeed);
            return Choice == TurnDirections.Clockwise ? speed : -speed;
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

    internal void DisassembleForMovement()
    {
        if (!IsRunning)
            return;
        Disassemble();
        _resumes = true;
    }

    protected override void TickServer()
    {
        base.TickServer();
        if (!_resumes || IsRemoved())
            return;
        _resumes = false;
        if (!IsRunning)
            AssembleNextTick = true;
    }

    private protected override void OnAssembled(BearingContraption contraption)
    {
        base.OnAssembled(contraption);
        AndesiteAdvancements.Windmill.AwardTo(this);
        if (contraption.Sails >= KineticSettings.SailsPerSpeed.Value * FastestSpeed)
            AndesiteAdvancements.StrongestWindmill.AwardTo(this);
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
        _resumes = tag.GetBoolean(ResumesTag);
    }

    private void SaveDetails(CompoundTag tag)
    {
        tag.PutFloat(LastGeneratedTag, _lastGenerated);
        tag.PutBoolean(ResumesTag, _resumes);
    }
}
