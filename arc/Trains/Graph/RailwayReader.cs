using System.Collections.Generic;
using Arc.Api.Networking;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Signals;
using ArcCreate.Trains.Travel;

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
            case RailwayChange.AddTrain:
                railway.Trains.Add(ReadTrain(railway, buffer));
                return;
            case RailwayChange.RemoveTrain:
                railway.Trains.Remove(buffer.ReadLong());
                return;
            case RailwayChange.DescribeTrain:
                DescribeTrain(railway, buffer);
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

    private static Train ReadTrain(Railway railway, PacketByteBuf buffer)
    {
        long id = buffer.ReadLong();
        bool isDoubleEnded = buffer.ReadBoolean();
        var carriages = new Carriage[buffer.ReadVarInt()];
        for (int i = 0; i < carriages.Length; i++)
            carriages[i] = ReadCarriage(buffer);
        var spacings = new int[carriages.Length - 1];
        for (int i = 0; i < spacings.Length; i++)
            spacings[i] = buffer.ReadVarInt();
        return new Train(railway, id, null, carriages, spacings, isDoubleEnded);
    }

    private static Carriage ReadCarriage(PacketByteBuf buffer)
    {
        TrainBogey first = MakeBogey(buffer.ReadBoolean());
        int spacing = buffer.ReadVarInt();
        TrainBogey second = MakeBogey(buffer.ReadBoolean());
        return new Carriage(first, spacing == 0 ? null : second, spacing);
    }

    private static TrainBogey MakeBogey(bool isLarge) => new(isLarge, new TravellingPoint(), new TravellingPoint());

    private static void DescribeTrain(Railway railway, PacketByteBuf buffer)
    {
        Train train = railway.Trains.Find(buffer.ReadLong());
        string name = buffer.ReadString();
        int look = buffer.ReadUnsignedByte();
        int color = buffer.ReadUnsignedByte();
        bool isScheduled = buffer.ReadBoolean();
        if (train == null)
            return;
        train.Name = name;
        train.Look = look;
        train.MapColor = color;
        train.IsScheduled = isScheduled;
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
