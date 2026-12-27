using ConsolesForever.Core;

namespace ArcCreate.Logistics.Chutes;

internal static class ChuteShapes
{
    private const int Steps = 8;
    private const double Pixel = 1.0 / 16.0;
    private const double SlopeStart = 5.0 * Pixel;

    private static readonly AABB s_cube = AABB.NewPermanent(0.0, 0.0, 0.0, 1.0, 1.0, 1.0);
    private static readonly AABB s_outline = AABB.NewPermanent(Pixel, 0.0, Pixel, 15.0 * Pixel, 1.0, 15.0 * Pixel);

    private static readonly AABB[] s_cubeBoxes = { s_cube };

    private static readonly AABB[] s_straightBoxes =
    {
        AABB.NewPermanent(Pixel, 0.5, Pixel, 15.0 * Pixel, 1.0, 15.0 * Pixel),
        AABB.NewPermanent(2.0 * Pixel, 0.0, 2.0 * Pixel, 14.0 * Pixel, 0.5, 14.0 * Pixel)
    };

    private static readonly AABB[] s_north = MakeSlope(Direction.North);
    private static readonly AABB[] s_south = MakeSlope(Direction.South);
    private static readonly AABB[] s_west = MakeSlope(Direction.West);
    private static readonly AABB[] s_east = MakeSlope(Direction.East);

    internal static AABB GetOutline(Direction facing, ChuteShape shape)
    {
        return facing == Direction.Down && shape != ChuteShape.Intersection ? s_outline : s_cube;
    }

    internal static AABB[] GetBoxes(Direction facing, ChuteShape shape)
    {
        if (shape == ChuteShape.Intersection)
            return s_cubeBoxes;
        if (facing == Direction.Down)
            return s_straightBoxes;
        if (facing.Axis == DirectionAxis.X)
            return facing == Direction.West ? s_west : s_east;
        return facing == Direction.North ? s_north : s_south;
    }

    private static AABB[] MakeSlope(Direction facing)
    {
        var boxes = new AABB[Steps];
        for (int i = 0; i < Steps; i++)
        {
            double near = (double)i / Steps;
            double far = near + 1.0 / Steps;
            double top = SlopeStart + near;
            if (facing.StepX + facing.StepZ < 0)
                (near, far) = (1.0 - far, 1.0 - near);
            boxes[i] = facing.Axis == DirectionAxis.X
                ? AABB.NewPermanent(near, 0.0, Pixel, far, top, 15.0 * Pixel)
                : AABB.NewPermanent(Pixel, 0.0, near, 15.0 * Pixel, top, far);
        }

        return boxes;
    }
}
