using System;
using Arc.Api.Client.Models;
using ArcCreate.Contraptions.Chassis;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Connected;

internal sealed class ChassisJoining : TextureJoining
{
    private static readonly JoinedSheet s_end = new(TileLayout.Full, "linear_chassis_end");
    private static readonly JoinedSheet s_stickyEnd = new(TileLayout.Full, "linear_chassis_end_sticky");

    private readonly JoinedSheet[] _sheets;

    internal ChassisJoining(string side)
    {
        _sheets = new[] { new JoinedSheet(TileLayout.Full, side), s_end, s_stickyEnd };
    }

    internal override ReadOnlySpan<JoinedSheet> GetSheets(int look) => _sheets;

    internal override bool Covers(JoinedSheet sheet, BlockState state, Direction face)
    {
        if (!IsEnd(state, face))
            return sheet == _sheets[0];
        return sheet == (ChassisBlock.IsSticky(state, face) ? s_stickyEnd : s_end);
    }

    protected override bool Matches(BlockState state, BlockState other, Direction face)
    {
        return LinearChassisBlock.IsSameRow(state, other);
    }

    protected override bool Joins(BlockModelContext context, BlockState other, BlockPos beside,
        Direction face, Direction across, Direction along)
    {
        return Matches(context.State, other, face) &&
               (!IsEnd(context.State, face) || !IsCovered(context, beside, face));
    }

    protected override Direction GetUp(BlockState state, Direction face)
    {
        return IsEnd(state, face) ? base.GetUp(state, face) : AxisMath.Positive(ChassisBlock.AxisOf(state));
    }

    protected override Direction GetRight(BlockState state, Direction face)
    {
        DirectionAxis axis = ChassisBlock.AxisOf(state);
        if (face.Axis == axis || axis == DirectionAxis.Y)
            return base.GetRight(state, face);
        if (face.Axis != DirectionAxis.Y)
            return Direction.Down;
        return axis == DirectionAxis.X ? Direction.North : Direction.East;
    }

    protected override bool FlipsAcross(BlockState state, Direction face)
    {
        return FlipsAlong(state, face) || !IsEnd(state, face) && ChassisBlock.AxisOf(state) == DirectionAxis.X &&
            face.Axis != DirectionAxis.Y;
    }

    protected override bool FlipsAlong(BlockState state, Direction face)
    {
        if (ChassisBlock.AxisOf(state) == DirectionAxis.Y)
            return false;
        return IsEnd(state, face) ? face.AxisDirection == AxisDirection.Positive : face == Direction.Down;
    }

    private static bool IsEnd(BlockState state, Direction face) => face.Axis == ChassisBlock.AxisOf(state);
}
