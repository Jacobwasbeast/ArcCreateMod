using System;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Graph;

internal sealed class EdgeCrossing
{
    private const string IdTag = "Id";
    private const string GroupTag = "Group";
    private const string PositionTag = "Position";
    private const string TargetPositionTag = "TargetPosition";
    private const double Nearness = 1.0 / 32.0;

    internal EdgeCrossing(long id, double position, EdgeEnds target, double targetPosition)
    {
        Id = id;
        Position = position;
        Target = target;
        TargetPosition = targetPosition;
    }

    internal long Id { get; }
    internal double Position { get; }
    internal EdgeEnds Target { get; }
    internal double TargetPosition { get; }
    internal long Group { get; set; }

    internal bool Matches(double position, EdgeEnds target)
    {
        return Math.Abs(position - Position) < Nearness && Target.Joins(target.First, target.Second);
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutLong(IdTag, Id);
        tag.PutLong(GroupTag, Group);
        tag.PutDouble(PositionTag, Position);
        tag.PutDouble(TargetPositionTag, TargetPosition);
        Target.Save(tag);
        return tag;
    }

    internal static EdgeCrossing Load(CompoundTag tag)
    {
        return new EdgeCrossing(tag.GetLong(IdTag), tag.GetDouble(PositionTag), EdgeEnds.Load(tag),
            tag.GetDouble(TargetPositionTag)) { Group = tag.GetLong(GroupTag) };
    }
}
