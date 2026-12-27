using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;

namespace ArcCreate.Trains.Graph;

internal sealed class TrackNode
{
    private readonly Dictionary<TrackNode, TrackEdge> _edges = new();

    internal TrackNode(int id, TrackNodeLocation location, Vector3d normal)
    {
        Id = id;
        Location = location;
        Normal = normal;
    }

    internal int Id { get; }
    internal TrackNodeLocation Location { get; }
    internal Vector3d Normal { get; }
    internal Vector3d Position => Location.Position;
    internal Dictionary<TrackNode, TrackEdge>.ValueCollection Edges => _edges.Values;

    internal TrackEdge FindEdge(TrackNode to) => to == null ? null : _edges.GetValueOrDefault(to);

    internal bool Put(TrackEdge edge)
    {
        if (FindEdge(edge.To)?.Data.Points.Count > 0)
            return false;
        _edges[edge.To] = edge;
        return true;
    }

    internal void Remove(TrackNode to) => _edges.Remove(to);
}
