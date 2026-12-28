using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;

namespace ArcCreate.Contraptions.Collisions;

internal sealed class ColliderList
{
    private const int StartCapacity = 16;
    private (Vector3d Centre, Vector3d Extents)[] _boxes = new (Vector3d Centre, Vector3d Extents)[StartCapacity];

    internal int Count { get; private set; }

    internal ref readonly (Vector3d Centre, Vector3d Extents) this[int index] => ref _boxes[index];

    internal void Clear() => Count = 0;

    internal void Add(AABB box)
    {
        Add(new Vector3d((box.MinX + box.MaxX) * 0.5, (box.MinY + box.MaxY) * 0.5, (box.MinZ + box.MaxZ) * 0.5),
            new Vector3d((box.MaxX - box.MinX) * 0.5, (box.MaxY - box.MinY) * 0.5, (box.MaxZ - box.MinZ) * 0.5));
    }

    internal void Add(Vector3d centre, Vector3d extents)
    {
        if (Count == _boxes.Length)
            System.Array.Resize(ref _boxes, Count * 2);
        _boxes[Count++] = (centre, extents);
    }
}
