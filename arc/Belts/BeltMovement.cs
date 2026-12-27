using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Belts;

internal sealed class BeltMovement : BlockMovement
{
    private const int HalfTurn = 2;

    public override void AddLinked(StructureSearch search, BlockPos pos, BlockState state)
    {
        BlockPos step = new BeltPath(state).Step;
        if (BeltBlock.PartOf(state) != BeltPart.End)
            search.Add(pos + step);
        if (BeltBlock.PartOf(state) != BeltPart.Start)
            search.Add(pos - step);
    }

    public override BlockState Turn(BlockState state, StructureTransform transform)
    {
        if (!transform.IsTilted)
            return base.Turn(state, transform);
        if (BeltBlock.SlopeOf(state).IsDiagonal && HorizontalKineticBlock.FacingOf(state).Axis == transform.Axis)
            return transform.Quarters == HalfTurn ? Flip(state) : state;
        for (int i = 0; i < transform.Quarters; i++)
            state = BeltBlock.SlopeOf(state).IsDiagonal ? TiltSlope(state) : Tilt(state, transform.Axis);
        return state;
    }

    private static BlockState Tilt(BlockState state, DirectionAxis around)
    {
        Direction facing = HorizontalKineticBlock.FacingOf(state);
        BeltSlope slope = BeltBlock.SlopeOf(state);
        bool isAlong = facing.Axis == around;
        bool isAlongZ = facing.Axis == DirectionAxis.Z;
        if (slope == BeltSlope.Vertical)
            return isAlong
                ? BeltBlock.With(state, facing.GetCounterClockWise(), BeltSlope.Sideways)
                : BeltBlock.With(state, isAlongZ ? facing.GetOpposite() : facing, BeltSlope.Horizontal);
        if (slope == BeltSlope.Sideways)
            return isAlong
                ? BeltBlock.With(state, facing, BeltSlope.Horizontal)
                : BeltBlock.With(state, facing.GetCounterClockWise(), BeltSlope.Vertical);
        return isAlong
            ? BeltBlock.With(state, facing, BeltSlope.Sideways)
            : BeltBlock.With(state, isAlongZ ? facing : facing.GetOpposite(), BeltSlope.Vertical);
    }

    private static BlockState TiltSlope(BlockState state)
    {
        Direction facing = HorizontalKineticBlock.FacingOf(state);
        BeltSlope slope = BeltBlock.SlopeOf(state);
        return AxisMath.IsPositive(facing) ^ slope == BeltSlope.Downward ^ facing.Axis == DirectionAxis.Z
            ? Flip(state)
            : BeltBlock.With(state, facing.GetOpposite(), slope);
    }

    private static BlockState Flip(BlockState state)
    {
        return BeltBlock.With(state, HorizontalKineticBlock.FacingOf(state),
            BeltBlock.SlopeOf(state) == BeltSlope.Upward ? BeltSlope.Downward : BeltSlope.Upward);
    }
}
