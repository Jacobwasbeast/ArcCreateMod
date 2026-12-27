using System;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;

namespace ArcCreate.Trains.Graph;

internal readonly record struct EdgeBounds(double West, double North, double East, double South)
{
    internal static EdgeBounds Of(TrackEdge edge)
    {
        if (edge.Curve != null)
        {
            AABB box = edge.Curve.Shape.Bounds;
            return new EdgeBounds(box.MinX, box.MinZ, box.MaxX, box.MaxZ);
        }

        Vector3d from = edge.From.Position;
        Vector3d to = edge.To.Position;
        return new EdgeBounds(Math.Min(from.X, to.X), Math.Min(from.Z, to.Z), Math.Max(from.X, to.X),
            Math.Max(from.Z, to.Z));
    }

    internal bool Touches(EdgeBounds other)
    {
        return West <= other.East && other.West <= East && North <= other.South && other.North <= South;
    }
}
