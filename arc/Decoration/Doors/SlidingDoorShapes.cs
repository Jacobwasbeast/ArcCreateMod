using ConsolesForever.Blocks.Building;
using ConsolesForever.Core;

namespace ArcCreate.Decoration.Doors;

internal static class SlidingDoorShapes
{
    private const double Pixel = 1.0 / 16.0;
    private const int Hinges = 2;
    private const int Facings = 4;

    private static readonly AABB[] s_slid = Make(3, 13);
    private static readonly AABB[] s_folded = Make(9, 3);

    internal static AABB Get(Direction facing, HingeSide hinge, bool folds)
    {
        return (folds ? s_folded : s_slid)[GetIndex(facing, hinge == DoorBlock.Right)];
    }

    private static int GetIndex(Direction facing, bool isRight) => facing.Data2D * Hinges + (isRight ? 1 : 0);

    private static AABB[] Make(int depth, int reach)
    {
        var shapes = new AABB[Facings * Hinges];
        foreach (Direction facing in DirectionPlane.Horizontal.Iterator())
        {
            shapes[GetIndex(facing, false)] = Make(facing, facing.GetCounterClockWise(), depth, reach);
            shapes[GetIndex(facing, true)] = Make(facing, facing.GetClockWise(), depth, reach);
        }

        return shapes;
    }

    private static AABB Make(Direction facing, Direction slide, int depth, int reach)
    {
        (double minX, double maxX) = GetSpan(facing.StepX, slide.StepX, depth, reach);
        (double minZ, double maxZ) = GetSpan(facing.StepZ, slide.StepZ, depth, reach);
        return AABB.NewPermanent(minX, 0.0, minZ, maxX, 1.0, maxZ);
    }

    private static (double Min, double Max) GetSpan(int facing, int slide, int depth, int reach)
    {
        if (facing != 0)
            return facing > 0 ? (0.0, depth * Pixel) : (1.0 - depth * Pixel, 1.0);
        return slide > 0 ? (1.0 - 3 * Pixel, 1.0 + reach * Pixel) : (-reach * Pixel, 3 * Pixel);
    }
}
