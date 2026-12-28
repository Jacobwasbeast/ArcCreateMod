using System;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Travel;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Running;

internal sealed record LostWheel(EdgeEnds Ends, double Position, bool WasOnCurve, Vector3d Place)
{
    private const string PositionTag = "Position";
    private const string CurveTag = "Curve";
    private const string PlaceTag = "Fallback";
    private const double FarthestNode = 32.0;
    private const double Tolerance = 1.0 / 64.0;
    private const double SameDirection = 1.0 - 1.0E-5;

    internal static LostWheel Of(TravellingPoint wheel)
    {
        TrackEdge edge = wheel.Edge;
        return new LostWheel(edge.Ends, wheel.Position, edge.Curve != null,
            edge.GetPosition(edge.Length == 0.0 ? 0.0 : wheel.Position / edge.Length));
    }

    internal (TrackEdge Edge, double Position)? Find(TrackGraph graph)
    {
        if (graph.FindEdge(Ends) is { } same)
            return (same, Position);
        if (WasOnCurve)
            return null;
        Vector3d along = (Ends.Second.Position - Ends.First.Position).Normalize();
        foreach (TrackNode node in graph.Nodes)
        {
            if (node.Location.Dimension != Ends.First.Dimension ||
                (node.Position - Place).LengthSquared > FarthestNode * FarthestNode)
                continue;
            foreach (TrackEdge edge in node.Edges)
                if (edge.Curve == null && edge.LeavingDirection.Dot(along) >= SameDirection &&
                    FindOn(edge) is { } position)
                    return (edge, position);
        }

        return null;
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        Ends.Save(tag);
        tag.PutDouble(PositionTag, Position);
        tag.PutBoolean(CurveTag, WasOnCurve);
        tag.Put(PlaceTag, CurveData.Write(Place));
        return tag;
    }

    internal static LostWheel Load(CompoundTag tag)
    {
        return new LostWheel(EdgeEnds.Load(tag), tag.GetDouble(PositionTag), tag.GetBoolean(CurveTag),
            CurveData.ReadVector(tag, PlaceTag));
    }

    private double? FindOn(TrackEdge edge)
    {
        Vector3d along = edge.LeavingDirection;
        Vector3d offset = Place - edge.From.Position;
        double position = offset.Dot(along);
        bool isOnEdge = position >= -Tolerance && position <= edge.Length + Tolerance &&
                        (offset - along * position).Length <= Tolerance;
        return isOnEdge ? Math.Clamp(position, 0.0, edge.Length) : null;
    }
}
