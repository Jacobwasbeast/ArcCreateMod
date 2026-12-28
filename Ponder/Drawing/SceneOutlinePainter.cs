using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ArcCreate.Rendering;
using ArcCreate.Rendering.Outlines;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Drawing;

internal sealed class SceneOutlinePainter
{
    private const float FullAlpha = 255.0f;

    private readonly Dictionary<Selection, ClusterOutline> _clusters = new();

    internal void Draw(SceneOutlines outlines, float partialTicks)
    {
        foreach (SceneOutline outline in outlines.All)
            Draw(outline, partialTicks);
    }

    private void Draw(SceneOutline outline, float partialTicks)
    {
        Vector3d from = outline.GetFrom(partialTicks);
        Vector3d to = outline.GetTo(partialTicks);
        BufferBuilder buffer = Beams.Begin(Vector3d.Zero, (int)outline.Colour,
            (int)(outline.GetAlpha(partialTicks) * FullAlpha));
        GlStateManager.PushMatrix();
        if (outline.Cluster is { IsEmpty: false } cluster)
        {
            Translate(Vector3d.CornerOf(FindOrigin(cluster)));
            FindCluster(cluster).AddEdges(buffer, outline.Width);
        }
        else if (outline.IsLine)
        {
            Beams.Add(buffer, Vec3.NewTemp(from.X, from.Y, from.Z), Vec3.NewTemp(to.X, to.Y, to.Z), outline.Width);
        }
        else
        {
            Translate(from);
            Vector3d size = to - from;
            BoxOutline.AddEdges(buffer, (float)size.X, (float)size.Y, (float)size.Z, outline.Width / 2.0f);
        }

        Beams.End();
        GlStateManager.PopMatrix();
    }

    private ClusterOutline FindCluster(Selection cluster)
    {
        if (_clusters.TryGetValue(cluster, out ClusterOutline outline))
            return outline;
        outline = new ClusterOutline(cluster.Blocks, FindOrigin(cluster));
        _clusters.Add(cluster, outline);
        return outline;
    }

    private static BlockPos FindOrigin(Selection cluster)
    {
        return new BlockPos(cluster.Bounds.X0, cluster.Bounds.Y0, cluster.Bounds.Z0);
    }

    private static void Translate(Vector3d offset)
    {
        GlStateManager.Translatef((float)offset.X, (float)offset.Y, (float)offset.Z);
    }
}
