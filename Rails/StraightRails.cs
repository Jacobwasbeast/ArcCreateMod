using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Blocks.Transport;
using ConsolesForever.Core;
using ConsolesForever.Entities.Vehicles;

namespace ArcCreate.Rails;

internal static class StraightRails
{
    private const double BrakeDivisor = 16.0;

    internal static Direction GetPointed(RailShape shape)
    {
        if (shape == RailShape.EastWest || shape == RailShape.AscendingWest)
            return Direction.West;
        if (shape == RailShape.AscendingEast)
            return Direction.East;
        return shape == RailShape.AscendingSouth ? Direction.South : Direction.North;
    }

    internal static RailShape Rotate(RailShape shape, Rotation rotation)
    {
        if (rotation == Rotation.Clockwise180 && !shape.IsAscending())
            return shape;
        return GetRail(shape).Rotate(rotation).GetValue(PoweredRailBlock.Shape);
    }

    internal static RailShape Mirror(RailShape shape, Mirror mirror)
    {
        return GetRail(shape).Mirror(mirror).GetValue(PoweredRailBlock.Shape);
    }

    internal static bool FlipsWhenRotated(RailShape rotated, Rotation rotation)
    {
        return rotation == Rotation.Clockwise180 ||
               GetPointed(rotated).Axis == DirectionAxis.Z == (rotation == Rotation.Counterclockwise90);
    }

    internal static bool FlipsWhenMirrored(RailShape mirrored, Mirror mirror)
    {
        return GetPointed(mirrored).Axis == DirectionAxis.Z == (mirror.Type == MirrorType.LeftRight);
    }

    internal static void Brake(BlockPos pos, Minecart cart)
    {
        cart.Xd = (pos.X + 0.5 - cart.X) / BrakeDivisor;
        cart.Yd = 0.0;
        cart.Zd = (pos.Z + 0.5 - cart.Z) / BrakeDivisor;
    }

    private static BlockState GetRail(RailShape shape)
    {
        return Blocks.PoweredRail.DefaultBlockState.SetValue(PoweredRailBlock.Shape, shape);
    }
}
