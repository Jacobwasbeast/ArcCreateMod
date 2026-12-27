using Arc.Api.Networking;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Targets;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Stations;

internal sealed class StationPoint : BlockEdgePoint
{
    private const string NameTag = "Name";
    private const string AssemblingTag = "Assembling";
    private const string DefaultName = "Track Station";
    private const double Imminent = 30.0;

    private Train _nearest;

    internal override EdgePointKind Kind => EdgePointKind.Station;
    internal string Name { get; set; } = DefaultName;
    internal bool IsAssembling { get; set; }
    internal Train PresentTrain => _nearest?.Station == this ? _nearest : null;

    internal Train ImminentTrain => PresentTrain ??
                                    (_nearest is { Navigation: { Destination: not null, Distance: <= Imminent } }
                                        ? _nearest
                                        : null);

    internal bool CanApproachFrom(TrackNode side) => IsPrimary(side) && !IsAssembling;

    internal override bool CanPass(TrackNode side) => !IsAssembling;

    internal void ReserveFor(Train train)
    {
        if (_nearest is not { Graph: not null } || _nearest.Navigation.Distance > train.Navigation.Distance)
            _nearest = train;
    }

    internal void Release(Train train)
    {
        if (_nearest == train)
            _nearest = null;
    }

    internal override void Attach(ITrackTargeting block, bool isForward)
    {
        base.Attach(block, isForward);
        IsAssembling = StationBlock.IsAssembling(block.Level.GetBlockState(block.Pos));
    }

    internal override void Save(CompoundTag tag)
    {
        base.Save(tag);
        tag.PutString(NameTag, Name);
        tag.PutBoolean(AssemblingTag, IsAssembling);
    }

    internal override void LoadSettings(CompoundTag tag)
    {
        Name = tag.GetString(NameTag);
        IsAssembling = tag.GetBoolean(AssemblingTag);
    }

    internal override void Write(PacketByteBuf buffer)
    {
        base.Write(buffer);
        buffer.WriteString(Name).WriteBoolean(IsAssembling);
    }

    internal override void Read(PacketByteBuf buffer)
    {
        base.Read(buffer);
        Name = buffer.ReadString();
        IsAssembling = buffer.ReadBoolean();
    }
}
