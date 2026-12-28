using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcCreate.Stock.Gauges;
using ArcCreate.Worlds;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Redstone.Links;

public sealed class RedstoneLinkBlockEntity : BlockEntity, ITickable, IBlockEntityClientSerializable, ILinked,
    IGaugeLink
{
    private const string FirstTag = "FrequencyFirst";
    private const string SecondTag = "FrequencyLast";
    private const string PositionTag = "LastKnownPosition";
    private const string TransmitterTag = "Transmitter";
    private const string ReceivedTag = "Receive";
    private const string ChangedTag = "ReceivedChanged";
    private const string SentTag = "Transmit";

    private bool _isLinked;
    private bool _isTransmitter;
    private bool _isReceptionNew;
    private int _sentPower;

    public RedstoneLinkBlockEntity()
    {
        Gauges = new GaugeLinks(this, this);
    }

    internal GaugeLinks Gauges { get; }
    internal FrequencyPair Frequencies { get; private set; }
    internal int ReceivedPower { get; private set; }

    FrequencyPair ILinked.Frequencies => Frequencies;

    BlockPos ILinked.Location => Pos;

    bool ILinked.IsAlive => !IsRemoved() && Level.HasChunkAt(Pos) && Level.GetBlockEntity(Pos) == this;

    bool ILinked.IsListening => !_isTransmitter;

    int ILinked.SentPower => _isTransmitter ? _sentPower : 0;

    GaugeLinks IGaugeLink.Gauges => Gauges;

    bool IGaugeLink.FeedsGauges => RedstoneLinkBlock.IsReceiver(Level.GetBlockState(Pos));

    bool IGaugeLink.PausesGauges => ReceivedPower > 0 && RedstoneLinkBlock.IsReceiver(Level.GetBlockState(Pos));

    bool IGaugeLink.IsRedstone => true;

    public override ulong GetType() => CreateLinks.LinkType.GetGameType();

    void IGaugeLink.OnGaugesChanged() => RedstoneLinkBlock.Transmit(Level, Pos, Level.GetBlockState(Pos));

    void ILinked.Receive(int power)
    {
        if (ReceivedPower == power)
            return;
        ReceivedPower = power;
        _isReceptionNew = true;
        Level.BlockEntityChanged(Pos, this);
    }

    internal void Transmit(int power)
    {
        if (_sentPower != power)
            Level.BlockEntityChanged(Pos, this);
        _sentPower = power;
        LinkNetworks.Update(Level, this);
    }

    internal void SetFrequency(bool isFirst, Frequency frequency)
    {
        if (Frequencies.Get(isFirst).Equals(frequency))
            return;
        LinkNetworks.Remove(Level, this);
        Frequencies = Frequencies.With(isFirst, frequency);
        LinkNetworks.Add(Level, this);
        Level.BlockEntityChanged(Pos, this);
        this.Sync();
    }

    public override void Tick()
    {
        BlockState state = Level.GetBlockState(Pos);
        if (Level.IsClientSide || state.GetBlock() is not RedstoneLinkBlock)
            return;
        bool isTransmitter = !RedstoneLinkBlock.IsReceiver(state);
        if (!_isLinked || _isTransmitter != isTransmitter)
        {
            _isLinked = true;
            _isTransmitter = isTransmitter;
            LinkNetworks.Add(Level, this);
        }

        Gauges.Tick();
        if (isTransmitter)
            return;
        if (RedstoneLinkBlock.MatchPower(Level, Pos, state, ReceivedPower > 0))
            _isReceptionNew = true;
        if (!_isReceptionNew)
            return;
        _isReceptionNew = false;
        RedstoneLinkBlock.UpdateNeighbours(Level, Pos, state);
        Gauges.NotifyPanels();
    }

    public override void SetRemoved()
    {
        Unload();
        base.SetRemoved();
    }

    internal void Unload()
    {
        if (!_isLinked)
            return;
        _isLinked = false;
        LinkNetworks.Remove(Level, this);
    }

    public override BlockEntity Clone()
    {
        var copy = new RedstoneLinkBlockEntity
        {
            Frequencies = Frequencies, ReceivedPower = ReceivedPower, _isTransmitter = _isTransmitter,
            _isReceptionNew = _isReceptionNew, _sentPower = _sentPower
        };
        Clone(copy);
        return copy;
    }

    public void FromClientTag(CompoundTag tag) => ReadFrequencies(tag);

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        WriteFrequencies(tag);
        return ClientTag.Fit(tag);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        ReadFrequencies(tag);
        Gauges.Load(tag);
        _isTransmitter = tag.GetBoolean(TransmitterTag);
        ReceivedPower = tag.GetInt(ReceivedTag);
        _isReceptionNew = tag.GetBoolean(ChangedTag);
        if (tag.GetLong(PositionTag) == Pos.CompressBlockPos())
            _sentPower = tag.GetInt(SentTag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        WriteFrequencies(tag);
        Gauges.Save(tag);
        tag.PutLong(PositionTag, Pos.CompressBlockPos());
        tag.PutBoolean(TransmitterTag, _isTransmitter);
        tag.PutInt(ReceivedTag, ReceivedPower);
        tag.PutBoolean(ChangedTag, _isReceptionNew);
        tag.PutInt(SentTag, _sentPower);
        return base.Save(tag);
    }

    private void ReadFrequencies(CompoundTag tag)
    {
        Frequencies = new FrequencyPair(Frequency.Load(tag, FirstTag), Frequency.Load(tag, SecondTag));
    }

    private void WriteFrequencies(CompoundTag tag)
    {
        Frequencies.First.Save(tag, FirstTag);
        Frequencies.Second.Save(tag, SecondTag);
    }
}
