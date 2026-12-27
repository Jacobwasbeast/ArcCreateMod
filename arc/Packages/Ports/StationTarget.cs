using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Stations;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Packages.Ports;

internal sealed class StationTarget : PortTarget
{
    internal const string KindName = "train_station";

    internal StationTarget(BlockPos offset) : base(offset)
    {
    }

    internal StationTarget(CompoundTag tag) : base(tag)
    {
    }

    internal override Item Icon => Item.ByBlock(CreateStations.Station);
    protected override string Kind => KindName;

    internal override bool Fits(PortBlockEntity port) => port is PostboxBlockEntity;

    internal override bool CanSend(PortBlockEntity port) => false;

    internal override bool Send(PortBlockEntity port, ItemInstance box) => false;

    internal override void Attach(PortBlockEntity port)
    {
        if (port is PostboxBlockEntity postbox && FindEntity(port) is StationBlockEntity { Station: { } station })
            postbox.Join(station.Mail);
    }

    internal override void Detach(PortBlockEntity port)
    {
        if (port is PostboxBlockEntity postbox)
            postbox.Leave((FindEntity(port) as StationBlockEntity)?.Station?.Mail);
    }

    internal override Vector3d? FindPoint(PortBlockEntity port)
    {
        return FindEntity(port) is StationBlockEntity ? Vector3d.CentreOf(port.Pos + Offset) : null;
    }
}
