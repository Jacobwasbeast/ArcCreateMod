using Arc.Api.Networking;
using ArcCreate.Trains.Targets;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Graph;

internal abstract class EdgePoint
{
    private const string IdTag = "Id";
    private const string PositionTag = "Position";

    internal abstract EdgePointKind Kind { get; }
    internal long Id { get; set; }
    internal EdgeEnds Ends { get; private set; }
    internal double Position { get; private set; }

    internal virtual bool CanMerge => false;

    internal void Place(EdgeEnds ends, double position)
    {
        Ends = ends;
        Position = position;
    }

    internal bool IsPrimary(TrackNode node) => Ends.Second == node.Location;

    internal double GetPositionOn(TrackEdge edge) => IsPrimary(edge.From) ? edge.Length - Position : Position;

    internal virtual bool CanShareWith(EdgePointKind kind, bool isForward) => false;

    internal virtual bool CanPass(TrackNode side) => true;

    internal abstract void Attach(ITrackTargeting block, bool isForward);

    internal abstract void Detach(Railway railway, BlockPos pos);

    internal abstract void Invalidate(Railway railway);

    internal virtual void Leave(TrackGraph graph)
    {
    }

    internal virtual void Tick(TrackGraph graph, bool isBeforeTrains)
    {
    }

    internal virtual void Save(CompoundTag tag)
    {
        tag.PutLong(IdTag, Id);
        tag.PutDouble(PositionTag, Position);
        Ends.Save(tag);
    }

    internal void Load(CompoundTag tag)
    {
        Id = tag.GetLong(IdTag);
        Place(EdgeEnds.Load(tag), tag.GetDouble(PositionTag));
        LoadPlaced(tag);
        LoadSettings(tag);
    }

    internal virtual void LoadSettings(CompoundTag tag)
    {
    }

    internal virtual void Write(PacketByteBuf buffer)
    {
        Ends.First.Write(buffer);
        Ends.Second.Write(buffer);
        buffer.WriteDouble(Position);
    }

    internal virtual void Read(PacketByteBuf buffer)
    {
        TrackNodeLocation first = TrackNodeLocation.Read(buffer);
        Place(new EdgeEnds(first, TrackNodeLocation.Read(buffer)), buffer.ReadDouble());
    }

    protected virtual void LoadPlaced(CompoundTag tag)
    {
    }

    protected void InvalidateBlock(Level level, BlockPos pos)
    {
        Railway.Load(level, pos);
        if (level.GetBlockEntity(pos) is not ITrackTargeting block)
            return;
        var settings = new CompoundTag();
        Save(settings);
        block.Target.Invalidate(settings);
    }

    protected void Remove(Railway railway)
    {
        railway.FindGraphOf(this)?.RemovePoint(this);
    }
}
