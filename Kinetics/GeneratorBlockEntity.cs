using ArcCreate.Equipment.Goggles.Info;
using ConsolesForever.Blocks.States;
using ConsolesForever.Nbt;

namespace ArcCreate.Kinetics;

public abstract class GeneratorBlockEntity : KineticBlockEntity
{
    private const string ProvidedTag = "Provided";

    private bool _restartNeeded = true;
    private float _shownCapacity;

    protected override void TickServer()
    {
        base.TickServer();
        if (!_restartNeeded || IsRemoved())
            return;
        _restartNeeded = false;
        UpdateGeneratedSpeed();
    }

    internal override void RemoveSource()
    {
        if (Source.HasValue && IsGenerating)
            _restartNeeded = true;
        base.RemoveSource();
    }

    internal override void Reorient(BlockState turned)
    {
        base.Reorient(turned);
        _restartNeeded = true;
    }

    protected override void OnDriven(KineticBlockEntity source)
    {
        if (System.Math.Abs(source.Speed) >= System.Math.Abs(GeneratedSpeed))
            _restartNeeded = false;
    }

    protected void UpdateGeneratedSpeed()
    {
        float before = Speed;
        if (TheoreticalSpeed != GeneratedSpeed)
            ApplySpeed(GeneratedSpeed);
        if (IsRemoved())
            return;
        RefreshCapacity();
        Network?.Update();
        OnSpeedChanged(before);
    }

    private void ApplySpeed(float speed)
    {
        if (speed == 0.0f)
        {
            if (Source.HasValue)
                return;
            DetachNeighbours();
            TheoreticalSpeed = 0.0f;
            Join(null);
            return;
        }

        if (Source.HasValue && System.Math.Abs(TheoreticalSpeed) >= System.Math.Abs(speed))
        {
            if (TheoreticalSpeed * speed < 0.0f)
                Level.DestroyBlock(Pos, true);
            return;
        }

        if (TheoreticalSpeed != 0.0f)
            DetachNeighbours();
        TheoreticalSpeed = speed;
        LeadNewNetwork();
        Connect();
    }

    private protected override void AddGoggleInfo(InfoText text)
    {
        base.AddGoggleInfo(text);
        if (_shownCapacity != 0.0f)
            KineticInfo.AddCapacity(text, _shownCapacity);
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        _shownCapacity = tag.GetFloat(ProvidedTag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        base.ToClientTag(tag);
        tag.PutFloat(ProvidedTag, ProvidedCapacity);
        return tag;
    }
}
