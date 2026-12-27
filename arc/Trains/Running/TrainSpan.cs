using ArcCreate.Contraptions.Geometry;

namespace ArcCreate.Trains.Running;

internal readonly record struct TrainSpan(Vector3d Start, Vector3d End, int Dimension)
{
    internal TrainSpan Reverse() => new(End, Start, Dimension);
}
