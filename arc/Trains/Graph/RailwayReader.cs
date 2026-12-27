using System.Collections.Generic;
using Arc.Api.Networking;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Signals;

namespace ArcCreate.Trains.Graph;

internal static class RailwayReader
{
    internal static void Read(PacketByteBuf buffer)
    {
        while (buffer.IsReadable())
            Apply((RailwayChange)buffer.ReadUnsignedByte(), buffer);
    }

    private static void Apply(RailwayChange change, PacketByteBuf buffer)
    {
        Railway railway = Railway.Client;
        switch (change)
        {
            case RailwayChange.Reset:
                Railway.Client = new Railway();
                return;
            case RailwayChange.ShowGroup:
                railway.Add(new SignalGroup(railway, buffer.ReadLong(), false) { Color = buffer.ReadUnsignedByte() });
                return;
            case RailwayChange.HideGroup:
                railway.RemoveGroup(buffer.ReadLong());
                return;
            case RailwayChange.AddGraph:
                railway.Add(new TrackGraph(railway, buffer.ReadLong()));
                return;
        }

        long id = buffer.ReadLong();
        Apply(change, buffer, railway.FindGraph(id) ?? new TrackGraph(railway, id));
    }

    private static void Apply(RailwayChange change, PacketByteBuf buffer, TrackGraph graph)
    {
        switch (change)
        {
            case RailwayChange.RemoveGraph:
                graph.Railway.Remove(graph);
                break;
            case RailwayChange.MergeGraphs:
                if (graph.Railway.FindGraph(buffer.ReadLong()) is { } other)
                    graph.Absorb(other);
                break;
            case RailwayChange.SplitGraph:
                SplitOff(graph, graph.FindNode(buffer.ReadVarInt()), buffer.ReadLong());
                break;
            case RailwayChange.AddNode:
                graph.AddNode(new TrackNode(buffer.ReadVarInt(), TrackNodeLocation.Read(buffer),
                    CurveData.ReadVector(buffer)));
                break;
            case RailwayChange.RemoveNode:
                if (graph.FindNode(buffer.ReadVarInt()) is { } node)
                    graph.RemoveNode(node);
                break;
            case RailwayChange.AddEdge:
                AddEdge(graph, buffer);
                break;
            case RailwayChange.ChangeEdge:
                ChangeEdge(graph, buffer);
                break;
            case RailwayChange.AddPoint:
                AddPoint(graph, buffer);
                break;
            case RailwayChange.RemovePoint:
                graph.ForgetPoint(buffer.ReadLong());
                break;
        }
    }

    private static void SplitOff(TrackGraph graph, TrackNode seed, long id)
    {
        if (seed != null)
            graph.Railway.Add(graph.Split(seed, id));
    }

    private static void AddEdge(TrackGraph graph, PacketByteBuf buffer)
    {
        TrackNode from = graph.FindNode(buffer.ReadVarInt());
        TrackNode to = graph.FindNode(buffer.ReadVarInt());
        Curve curve = buffer.ReadBoolean() ? CurveData.ReadCurve(buffer) : null;
        if (from != null && to != null)
            graph.Connect(from, to, curve);
    }

    private static void ChangeEdge(TrackGraph graph, PacketByteBuf buffer)
    {
        TrackNode from = graph.FindNode(buffer.ReadVarInt());
        TrackEdge edge = from?.FindEdge(graph.FindNode(buffer.ReadVarInt()));
        if (from == null)
            buffer.ReadVarInt();
        long group = buffer.ReadLong();
        var points = new List<EdgePoint>();
        for (int left = buffer.ReadVarInt(); left > 0; left--)
            if (graph.FindPoint(buffer.ReadLong()) is { } point)
                points.Add(point);
        edge?.Data.Restore(group, points);
    }

    private static void AddPoint(TrackGraph graph, PacketByteBuf buffer)
    {
        int kind = buffer.ReadUnsignedByte();
        long id = buffer.ReadLong();
        EdgePoint point = graph.FindPoint(id) ?? EdgePointKind.Create(kind);
        point.Id = id;
        point.Read(buffer);
        graph.RestorePoint(point);
    }
}
