using ConsolesForever.Core;

namespace ArcCreate.Kinetics;

internal sealed class FacingBoxes
{
    private const double Pixels = 16.0;
    private readonly AABB[] _boxes = new AABB[Direction.Values.Count];

    internal FacingBoxes(double depth)
    {
        double reach = depth / Pixels;
        foreach (Direction side in Direction.Values)
            _boxes[side.Data3D] = AABB.NewPermanent(From(side.StepX, reach), From(side.StepY, reach),
                From(side.StepZ, reach), To(side.StepX, reach), To(side.StepY, reach), To(side.StepZ, reach));
    }

    internal AABB Get(Direction facing) => _boxes[facing.Data3D];

    private static double From(int step, double reach) => step < 0 ? 1.0 - reach : 0.0;

    private static double To(int step, double reach) => step > 0 ? reach : 1.0;
}
