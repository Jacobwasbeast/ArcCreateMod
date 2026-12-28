using Arc.Api.Client.Rendering;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Signals;
using ArcCreate.Trains.Targets;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Tracks;

internal static class SignalSections
{
    private const double Range = 50.0;
    private const double Gap = 1.0 / 16.0;
    private const float Width = 1.0f / 8.0f;
    private const int Solid = 255;

    private static readonly Vector3d s_lift = new(0.0, 9.0 / 64.0, 0.0);

    private static readonly int[] s_colors =
        { 0xEBC255, 0x51C054, 0x5391E1, 0xE36E36, 0xCB92BA, 0xA43538, 0x6EDAD9, 0xA17C58, 0xE5E1DC };

    internal static void Draw(WorldRenderContext context, LocalPlayer player)
    {
        if (player.GetMainHandItem().GetItem() is not TargetItem item || item.Kind != EdgePointKind.Signal)
            return;
        var eye = new Vector3d(player.X, player.Y, player.Z);
        int dimension = Railway.GetDimension(player.Level);
        BufferBuilder buffer = Beams.Begin(context, s_colors[0], Solid);
        foreach (TrackGraph graph in Railway.Client.Graphs)
            foreach (TrackNode node in graph.Nodes)
                if (node.Location.Dimension == dimension)
                    foreach (TrackEdge edge in node.Edges)
                        if (edge.From.Id < edge.To.Id && !edge.IsBetweenDimensions &&
                            (IsNear(edge.From, eye) || IsNear(edge.To, eye)))
                            AddEdge(buffer, graph, edge);
        Beams.End();
    }

    private static bool IsNear(TrackNode node, Vector3d eye) => (node.Position - eye).LengthSquared < Range * Range;

    private static void AddEdge(BufferBuilder buffer, TrackGraph graph, TrackEdge edge)
    {
        double start = 0.0;
        long group = edge.Data.GetGroup(graph);
        foreach (EdgePoint point in edge.Data.Points)
        {
            if (point is not SignalBoundary signal)
                continue;
            double end = signal.GetPositionOn(edge);
            AddSection(buffer, edge, start, end - Gap, signal.GetGroup(edge.From));
            start = end + Gap;
            group = signal.GetGroup(edge.To);
        }

        AddSection(buffer, edge, start, edge.Length, group);
    }

    private static void AddSection(BufferBuilder buffer, TrackEdge edge, double start, double end, long group)
    {
        if (end <= start || Railway.Client.FindGroup(group) is not { } shown)
            return;
        buffer.SetColor(s_colors[shown.Color], Solid);
        int pieces = 1;
        if (edge.Curve is { } curve)
            pieces += (int)((end - start) / edge.Length * curve.Shape.Segments);
        Vector3d previous = edge.GetPosition(start / edge.Length) + s_lift;
        for (int i = 1; i <= pieces; i++)
        {
            double at = start + (end - start) * i / pieces;
            Vector3d next = edge.GetPosition(at / edge.Length) + s_lift;
            Beams.Add(buffer, ToVec3(previous), ToVec3(next), Width);
            previous = next;
        }
    }

    private static Vec3 ToVec3(Vector3d point) => Vec3.NewTemp(point.X, point.Y, point.Z);
}
