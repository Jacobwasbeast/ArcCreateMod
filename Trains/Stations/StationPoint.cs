using System;
using System.Collections.Generic;
using Arc.Api.Networking;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Mail;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Targets;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Server;

namespace ArcCreate.Trains.Stations;

internal sealed class StationPoint : BlockEdgePoint
{
    private const string NameTag = "Name";
    private const string AssemblingTag = "Assembling";
    private const string PortsTag = "Ports";
    private const string MapsTag = "Maps";
    private const string DefaultName = "Track Station";
    private const double Imminent = 30.0;

    private Train _nearest;

    internal override EdgePointKind Kind => EdgePointKind.Station;
    internal string Name { get; set; } = DefaultName;
    internal bool IsAssembling { get; set; }
    internal StationMail Mail { get; } = new();
    internal HashSet<int> Maps { get; } = new();
    private Level Level => MinecraftServer.Instance.GetLevel(BlockDimension);
    internal Train PresentTrain => _nearest?.Station == this ? _nearest : null;

    internal Train ImminentTrain => PresentTrain ??
                                    (_nearest is { Navigation: { Destination: not null, Distance: <= Imminent } }
                                        ? _nearest
                                        : null);

    internal bool CanApproachFrom(TrackNode side) => IsPrimary(side) && !IsAssembling;

    internal override bool CanPass(TrackNode side) => !IsAssembling;

    internal bool HoldsMail(Predicate<ItemInstance> isWanted) => Mail.Holds(Level, isWanted);

    internal void ExchangeMail(Train train) => Mail.Exchange(train, Level);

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
        tag.Put(PortsTag, Mail.Save());
        var maps = new int[Maps.Count];
        Maps.CopyTo(maps);
        tag.PutIntArray(MapsTag, maps);
    }

    internal override void LoadSettings(CompoundTag tag)
    {
        Name = tag.GetString(NameTag);
        IsAssembling = tag.GetBoolean(AssemblingTag);
        Mail.Load(tag.GetList(PortsTag, Tag.TagCompound));
        Maps.Clear();
        Maps.UnionWith(tag.GetIntArray(MapsTag));
    }

    internal override void Write(PacketByteBuf buffer)
    {
        base.Write(buffer);
        buffer.WriteString(Name).WriteBoolean(IsAssembling).WriteVarInt(Maps.Count);
        foreach (int map in Maps)
            buffer.WriteVarInt(map);
    }

    internal override void Read(PacketByteBuf buffer)
    {
        base.Read(buffer);
        Name = buffer.ReadString();
        IsAssembling = buffer.ReadBoolean();
        Maps.Clear();
        for (int left = buffer.ReadVarInt(); left > 0; left--)
            Maps.Add(buffer.ReadVarInt());
    }
}
