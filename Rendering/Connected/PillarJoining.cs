using Arc.Api.Client.Models;
using ArcCreate.Decoration.Palettes;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Connected;

internal sealed class PillarJoining : SheetJoining
{
    internal PillarJoining(JoinedSheet sides, JoinedSheet ends) : base(sides, ends)
    {
    }

    protected override bool IsEnd(BlockState state, Direction face) => face.Axis == AxisOf(state);

    protected override bool Joins(BlockModelContext context, BlockState other, BlockPos beside, Direction face,
        Direction across, Direction along)
    {
        BlockState state = context.State;
        DirectionAxis axis = AxisOf(state);
        if (other.GetBlock() != state.GetBlock() || AxisOf(other) != axis)
            return false;
        if (face.Axis == axis && IsCovered(context, beside, face))
            return false;
        if (across != null && across.Axis != axis && !JoinedPillarBlock.IsJoined(state, across))
            return false;
        return along == null || along.Axis == axis || JoinedPillarBlock.IsJoined(state, along) &&
            JoinedPillarBlock.IsJoined(other, along.GetOpposite());
    }

    protected override Direction GetUp(BlockState state, Direction face)
    {
        DirectionAxis axis = AxisOf(state);
        if (axis == DirectionAxis.X && face.Axis == DirectionAxis.Y)
            return Direction.East;
        if (axis == DirectionAxis.Y || face.Axis == axis || face.Axis == DirectionAxis.Y)
            return base.GetUp(state, face);
        return axis == DirectionAxis.X ? Direction.East : Direction.North;
    }

    protected override Direction GetRight(BlockState state, Direction face)
    {
        DirectionAxis axis = AxisOf(state);
        if (axis == DirectionAxis.X && face.Axis == DirectionAxis.Y)
            return Direction.North;
        if (axis == DirectionAxis.Y || face.Axis == axis || face.Axis == DirectionAxis.Y)
            return base.GetRight(state, face);
        return Direction.Get(face.AxisDirection, DirectionAxis.Y);
    }

    protected override bool FlipsAcross(BlockState state, Direction face)
    {
        DirectionAxis axis = AxisOf(state);
        if (axis == DirectionAxis.Y || face.AxisDirection == AxisDirection.Positive)
            return false;
        return axis == DirectionAxis.X ? face.Axis != DirectionAxis.X : face != Direction.North;
    }

    protected override bool FlipsAlong(BlockState state, Direction face)
    {
        DirectionAxis axis = AxisOf(state);
        if (axis == DirectionAxis.X && face == Direction.North || axis == DirectionAxis.Z && face == Direction.West)
            return false;
        return FlipsAcross(state, face);
    }

    private static DirectionAxis AxisOf(BlockState state)
    {
        return state.GetValue(RotatedPillarBlock.RotatedPillarBlockAxisProperty);
    }
}
