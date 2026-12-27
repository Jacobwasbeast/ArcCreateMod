using ConsolesForever.Core;

namespace ArcCreate.Logistics.Funnels;

internal static class FunnelShapes
{
    private static readonly AABB[] s_floor =
    {
        SidedBoxes.Make((2, -2, 2, 14, 8, 14)), SidedBoxes.Make((1, 1, 1, 15, 8, 15)),
        SidedBoxes.Make((0, 4, 0, 16, 10, 16))
    };

    private static readonly AABB[] s_ceiling =
    {
        SidedBoxes.Make((2, 8, 2, 14, 18, 14)), SidedBoxes.Make((1, 8, 1, 15, 15, 15)),
        SidedBoxes.Make((0, 6, 0, 16, 12, 16))
    };

    private static readonly AABB s_floorOutline = SidedBoxes.Surround(s_floor);
    private static readonly AABB s_ceilingOutline = SidedBoxes.Surround(s_ceiling);

    private static readonly SidedBoxes s_wall = new((2, 2, 14, 14, 14, 18), (1, 8, 12, 15, 15, 14),
        (0.1, 13, 7, 15.9, 15, 11), (0.1, 9, 8, 15.9, 13, 12), (0.1, 5, 9, 15.9, 9, 13), (0.1, 1, 10, 15.9, 5, 14),
        (0.1, -1, 11, 15.9, 1, 15));

    private static readonly SidedBoxes s_across = new((2, -2, 14, 14, 14, 18), (1, 8, 12, 15, 15, 14),
        (0.1, 13, 7, 15.9, 15, 11), (0.1, 9, 8, 15.9, 13, 12), (0.1, 5, 9, 15.9, 9, 13), (0.1, 1, 10, 15.9, 5, 14),
        (0.1, -3, 11, 15.9, 1, 15));

    private static readonly SidedBoxes s_retracted = new((2, -2, 14, 14, 14, 18), (0, -5, 8, 16, 16, 14));

    private static readonly SidedBoxes s_extended = new((2, -2, 14, 14, 14, 18), (3, -4, 10, 13, 13, 14),
        (2, -4, 6, 14, 14, 10), (0, -5, 0, 16, 16, 6));

    private static readonly SidedBoxes s_back = new((0, 0, 12, 16, 16, 16));

    internal static AABB[] GetBoxes(Direction facing)
    {
        return facing == Direction.Down ? s_ceiling : facing == Direction.UP ? s_floor : s_wall.Get(facing);
    }

    internal static AABB GetOutline(Direction facing)
    {
        return facing == Direction.Down ? s_ceilingOutline :
            facing == Direction.UP ? s_floorOutline : s_wall.GetOutline(facing);
    }

    internal static AABB[] GetBoxes(Direction facing, FunnelShape shape) => Find(shape).Get(facing);

    internal static AABB GetOutline(Direction facing, FunnelShape shape) => Find(shape).GetOutline(facing);

    internal static AABB[] GetBack(Direction facing) => s_back.Get(facing);

    private static SidedBoxes Find(FunnelShape shape)
    {
        return shape == FunnelShape.Retracted ? s_retracted : shape == FunnelShape.Extended ? s_extended : s_across;
    }
}
