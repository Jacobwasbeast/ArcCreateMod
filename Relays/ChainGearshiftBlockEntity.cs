using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Nbt;

namespace ArcCreate.Relays;

public sealed class ChainGearshiftBlockEntity : ChainDriveBlockEntity
{
    private const string SignalTag = "Signal";
    private const int SignalCheckInterval = 40;
    private const float SignalSteps = 16.0f;

    private int _signal;
    private bool _signalChanged;
    private int _untilSignalCheck;

    protected override float Ratio => _signal == 0 ? 1.0f : 1.0f + (_signal + 1) / SignalSteps;

    public override ulong GetType() => CreateRotation.ChainGearshiftType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new ChainGearshiftBlockEntity();
        Clone(copy);
        return copy;
    }

    internal void CheckSignal()
    {
        if (Level.GetBestNeighborSignal(Pos) != _signal)
            _signalChanged = true;
    }

    protected override void TickServer()
    {
        base.TickServer();
        if (IsRemoved())
            return;
        if (_untilSignalCheck-- <= 0)
        {
            _untilSignalCheck = SignalCheckInterval;
            CheckSignal();
        }

        if (!_signalChanged)
            return;
        _signalChanged = false;
        DetachNeighbours();
        RemoveSource();
        _signal = Level.GetBestNeighborSignal(Pos);
        Connect();
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _signal = tag.GetInt(SignalTag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        tag.PutInt(SignalTag, _signal);
        return tag;
    }
}
