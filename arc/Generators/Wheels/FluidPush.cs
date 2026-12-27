using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcCreate.Generators.Wheels;

internal static class FluidPush
{
    private const int FallingDepth = 8;
    private const double FallingPull = 6.0;
    private const double Threshold = 0.5;

    internal static int Around(Level level, BlockPos pos, DirectionAxis axis, BlockPos offset)
    {
        (double x, double y, double z) = FlowAt(level, pos + offset);
        if (axis == DirectionAxis.X)
            x = 0.0;
        else if (axis == DirectionAxis.Y)
            y = 0.0;
        else
            z = 0.0;
        double length = System.Math.Sqrt(x * x + y * y + z * z) *
                        System.Math.Sqrt(offset.X * offset.X + offset.Y * offset.Y + offset.Z * offset.Z);
        if (length == 0.0)
            return 0;
        (int turnX, int turnY, int turnZ) = axis.Id switch
        {
            DirectionAxisAxis.X => (0, -offset.Z, offset.Y),
            DirectionAxisAxis.Y => (offset.Z, 0, -offset.X),
            _ => (-offset.Y, offset.X, 0)
        };
        double push = (x * turnX + y * turnY + z * turnZ) / length;
        return System.Math.Abs(push) > Threshold ? System.Math.Sign(push) : 0;
    }

    private static (double, double, double) FlowAt(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() == GameBlocks.BubbleColumn)
            return (0.0, state.GetValue(BubbleColumnSegment.Drag) ? -1.0 : 1.0, 0.0);
        if (state.GetBlock() is not LiquidBlock liquid)
            return (0.0, 0.0, 0.0);
        Vec3 flow = liquid.GetFlow(level, pos, state);
        double fall = liquid.GetDepth(level, pos) >= FallingDepth && IsAgainstWall(level, pos) ? FallingPull : 0.0;
        return (flow.X, flow.Y - fall, flow.Z);
    }

    private static bool IsAgainstWall(Level level, BlockPos pos)
    {
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
        {
            BlockPos beside = pos.Relative(side);
            if (IsWall(level, beside, side) || IsWall(level, beside.Above(), side))
                return true;
        }

        return false;
    }

    private static bool IsWall(Level level, BlockPos pos, Direction side)
    {
        BlockState state = level.GetBlockState(pos);
        return state.GetBlock() is not LiquidBlock && state.GetBlock().IsSolidFace(level, pos, side.GetOpposite());
    }
}
