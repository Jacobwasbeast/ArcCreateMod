using ArcCreate.Contraptions.Geometry;

namespace ArcCreate.Trains.Carriages;

internal readonly record struct LoosePlace(Vector3d Place, Vector3d Front, Vector3d Back)
{
    internal LoosePlace Since(LoosePlace before)
    {
        return new LoosePlace(Place - before.Place, Front - before.Front, Back - before.Back);
    }
}
