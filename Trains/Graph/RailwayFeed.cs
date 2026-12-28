using System.Collections.Generic;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Signals;
using ConsolesForever.Server;
using ConsolesForever.Server.Players;

namespace ArcCreate.Trains.Graph;

internal sealed class RailwayFeed
{
    private const int FullPacket = 24000;

    private readonly List<PacketByteBuf> _full = new();
    private PacketByteBuf _current = PacketByteBufs.Create();

    internal static Identifier Channel { get; } = new(CreateMod.Id, "railway");

    internal void AddGraph(TrackGraph graph) => Begin(RailwayChange.AddGraph).WriteLong(graph.Id);

    internal void RemoveGraph(TrackGraph graph) => Begin(RailwayChange.RemoveGraph).WriteLong(graph.Id);

    internal void Merge(TrackGraph kept, TrackGraph other)
    {
        Begin(RailwayChange.MergeGraphs).WriteLong(kept.Id).WriteLong(other.Id);
    }

    internal void Split(TrackGraph graph, TrackNode seed, long id)
    {
        Begin(RailwayChange.SplitGraph).WriteLong(graph.Id).WriteVarInt(seed.Id).WriteLong(id);
    }

    internal void AddNode(TrackGraph graph, TrackNode node)
    {
        PacketByteBuf buffer = Begin(RailwayChange.AddNode).WriteLong(graph.Id).WriteVarInt(node.Id);
        node.Location.Write(buffer);
        CurveData.Write(buffer, node.Normal);
    }

    internal void RemoveNode(TrackGraph graph, TrackNode node)
    {
        Begin(RailwayChange.RemoveNode).WriteLong(graph.Id).WriteVarInt(node.Id);
    }

    internal void AddEdge(TrackGraph graph, TrackEdge edge)
    {
        PacketByteBuf buffer = Begin(RailwayChange.AddEdge).WriteLong(graph.Id);
        WriteEnds(buffer, edge).WriteBoolean(edge.Curve != null);
        if (edge.Curve != null)
            CurveData.Write(buffer, edge.Curve);
    }

    internal void ChangeEdge(TrackGraph graph, TrackEdge edge)
    {
        PacketByteBuf buffer = Begin(RailwayChange.ChangeEdge).WriteLong(graph.Id);
        WriteEnds(buffer, edge).WriteLong(edge.Data.OwnGroup).WriteVarInt(edge.Data.Points.Count);
        foreach (EdgePoint point in edge.Data.Points)
            buffer.WriteLong(point.Id);
    }

    internal void AddPoint(TrackGraph graph, EdgePoint point)
    {
        PacketByteBuf buffer = Begin(RailwayChange.AddPoint).WriteLong(graph.Id).WriteByte(point.Kind.Id)
            .WriteLong(point.Id);
        point.Write(buffer);
    }

    internal void RemovePoint(TrackGraph graph, EdgePoint point)
    {
        Begin(RailwayChange.RemovePoint).WriteLong(graph.Id).WriteLong(point.Id);
    }

    internal void ShowGroup(SignalGroup group)
    {
        Begin(RailwayChange.ShowGroup).WriteLong(group.Id).WriteByte(group.Color);
    }

    internal void HideGroup(long id) => Begin(RailwayChange.HideGroup).WriteLong(id);

    internal void AddTrain(Train train)
    {
        PacketByteBuf buffer = Begin(RailwayChange.AddTrain).WriteLong(train.Id).WriteBoolean(train.IsDoubleEnded)
            .WriteVarInt(train.Carriages.Count);
        foreach (Carriage carriage in train.Carriages)
            buffer.WriteBoolean(carriage.LeadingBogey.IsLarge).WriteVarInt(carriage.Spacing)
                .WriteBoolean(carriage.TrailingBogey.IsLarge);
        foreach (int spacing in train.Spacings)
            buffer.WriteVarInt(spacing);
        DescribeTrain(train);
    }

    internal void DescribeTrain(Train train)
    {
        Begin(RailwayChange.DescribeTrain).WriteLong(train.Id).WriteString(train.Name).WriteByte(train.Look)
            .WriteByte(train.MapColor).WriteBoolean(train.IsScheduled);
    }

    internal void RemoveTrain(Train train) => Begin(RailwayChange.RemoveTrain).WriteLong(train.Id);

    internal void Send(MinecraftServer server)
    {
        if (_full.Count == 0 && _current.WriterIndex() == 0)
            return;
        List<ServerPlayer> players = PlayerLookup.All(server);
        foreach (PacketByteBuf packet in TakePackets())
            foreach (ServerPlayer player in players)
                ServerPlayNetworking.Send(player, Channel, packet.Copy());
    }

    internal static void SendAll(Railway railway, ServerPlayer player)
    {
        var feed = new RailwayFeed();
        feed.Begin(RailwayChange.Reset);
        foreach (SignalGroup group in railway.Groups)
            feed.ShowGroup(group);
        foreach (TrackGraph graph in railway.Graphs)
            feed.Describe(graph);
        foreach (Train train in railway.Trains.All)
            feed.AddTrain(train);
        foreach (PacketByteBuf packet in feed.TakePackets())
            ServerPlayNetworking.Send(player, Channel, packet);
    }

    private static PacketByteBuf WriteEnds(PacketByteBuf buffer, TrackEdge edge)
    {
        return buffer.WriteVarInt(edge.From.Id).WriteVarInt(edge.To.Id);
    }

    private void Describe(TrackGraph graph)
    {
        AddGraph(graph);
        foreach (TrackNode node in graph.Nodes)
            AddNode(graph, node);
        foreach (TrackNode node in graph.Nodes)
            foreach (TrackEdge edge in node.Edges)
                if (edge.From.Id < edge.To.Id)
                    AddEdge(graph, edge);
        foreach (EdgePoint point in graph.Points)
            AddPoint(graph, point);
        foreach (TrackNode node in graph.Nodes)
            foreach (TrackEdge edge in node.Edges)
                if (edge.Data.OwnGroup != 0L || edge.Data.Points.Count > 0)
                    ChangeEdge(graph, edge);
    }

    private PacketByteBuf Begin(RailwayChange change)
    {
        if (_current.WriterIndex() > FullPacket)
        {
            _full.Add(_current);
            _current = PacketByteBufs.Create();
        }

        return _current.WriteByte((int)change);
    }

    private List<PacketByteBuf> TakePackets()
    {
        var packets = new List<PacketByteBuf>(_full) { _current };
        _full.Clear();
        _current = PacketByteBufs.Create();
        return packets;
    }
}
