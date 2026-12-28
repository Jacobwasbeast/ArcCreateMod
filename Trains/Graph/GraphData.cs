using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Curves;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Graph;

internal static class GraphData
{
    private const string IdTag = "Id";
    private const string NodesTag = "Nodes";
    private const string EdgesTag = "Edges";
    private const string PointsTag = "Points";
    private const string KindTag = "Kind";
    private const string LocationTag = "Location";
    private const string NormalTag = "Normal";
    private const string FromTag = "From";
    private const string ToTag = "To";
    private const string CurveTag = "Curve";
    private const string AheadTag = "Ahead";
    private const string BackTag = "Back";

    internal static CompoundTag Save(TrackGraph graph)
    {
        var tag = new CompoundTag();
        tag.PutLong(IdTag, graph.Id);
        var indices = new Dictionary<TrackNode, int>();
        var nodes = new ListTag();
        foreach (TrackNode node in graph.Nodes)
        {
            indices.Add(node, indices.Count);
            nodes.Add(SaveNode(node));
        }

        var edges = new ListTag();
        foreach (TrackNode node in graph.Nodes)
            foreach (TrackEdge edge in node.Edges)
                if (indices[node] < indices[edge.To])
                    edges.Add(SaveEdge(edge, indices[node], indices[edge.To]));
        var points = new ListTag();
        foreach (EdgePoint point in graph.Points)
            points.Add(SavePoint(point));
        tag.Put(NodesTag, nodes);
        tag.Put(EdgesTag, edges);
        tag.Put(PointsTag, points);
        return tag;
    }

    internal static TrackGraph Load(Railway railway, CompoundTag tag)
    {
        var graph = new TrackGraph(railway, tag.GetLong(IdTag));
        ListTag points = tag.GetList(PointsTag, Tag.TagCompound);
        for (int i = 0; i < points.Size(); i++)
        {
            CompoundTag saved = points.GetCompound(i);
            if (EdgePointKind.Create(saved.GetInt(KindTag)) is not { } point)
                continue;
            point.Load(saved);
            graph.RestorePoint(point);
        }

        var nodes = new List<TrackNode>();
        ListTag savedNodes = tag.GetList(NodesTag, Tag.TagCompound);
        for (int i = 0; i < savedNodes.Size(); i++)
        {
            CompoundTag saved = savedNodes.GetCompound(i);
            Vector3d normal = CurveData.ReadVector(saved, NormalTag);
            var node = new TrackNode(railway.TakeNodeId(),
                TrackNodeLocation.Load(saved.GetCompound(LocationTag)), normal);
            nodes.Add(node);
            graph.RestoreNode(node);
        }

        ListTag edges = tag.GetList(EdgesTag, Tag.TagCompound);
        for (int i = 0; i < edges.Size(); i++)
            LoadEdge(graph, nodes, edges.GetCompound(i));
        return graph;
    }

    private static CompoundTag SaveNode(TrackNode node)
    {
        var tag = new CompoundTag();
        tag.Put(LocationTag, node.Location.Save());
        tag.Put(NormalTag, CurveData.Write(node.Normal));
        return tag;
    }

    private static CompoundTag SaveEdge(TrackEdge edge, int from, int to)
    {
        var tag = new CompoundTag();
        tag.PutInt(FromTag, from);
        tag.PutInt(ToTag, to);
        if (edge.Curve != null)
            tag.Put(CurveTag, CurveData.Write(edge.Curve, BlockPos.Zero));
        tag.Put(AheadTag, edge.Data.Save());
        tag.Put(BackTag, edge.Opposite.Data.Save());
        return tag;
    }

    private static CompoundTag SavePoint(EdgePoint point)
    {
        var tag = new CompoundTag();
        tag.PutInt(KindTag, point.Kind.Id);
        point.Save(tag);
        return tag;
    }

    private static void LoadEdge(TrackGraph graph, List<TrackNode> nodes, CompoundTag tag)
    {
        int first = tag.GetInt(FromTag);
        int second = tag.GetInt(ToTag);
        if (first >= nodes.Count || second >= nodes.Count)
            return;
        Curve curve = tag.Contains(CurveTag) ? CurveData.Read(tag.GetCompound(CurveTag), BlockPos.Zero) : null;
        var ahead = new TrackEdge(nodes[first], nodes[second], curve);
        var back = new TrackEdge(nodes[second], nodes[first], curve?.Reverse());
        ahead.Data.Load(tag.GetCompound(AheadTag), graph);
        back.Data.Load(tag.GetCompound(BackTag), graph);
        nodes[first].Put(ahead);
        nodes[second].Put(back);
    }
}
