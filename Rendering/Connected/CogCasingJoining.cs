using System;
using Arc.Api.Client.Models;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Connected;

internal sealed class CogCasingJoining : CasingJoining
{
    private readonly JoinedSheet _casing;
    private readonly JoinedSheet _upright;
    private readonly JoinedSheet _level;
    private readonly JoinedSheet[] _sheets;

    internal CogCasingJoining(JoinedSheet casing, string side = null) : base(casing, IsClosedEnd)
    {
        _casing = casing;
        _sheets = new[] { casing };
        if (side == null)
            return;
        _upright = new JoinedSheet(TileLayout.Vertical, side);
        _level = new JoinedSheet(TileLayout.Horizontal, side);
        _sheets = new[] { casing, _upright, _level };
    }

    private bool HasSides => _upright != null;

    internal override ReadOnlySpan<JoinedSheet> GetSheets(int look) => _sheets;

    internal override bool Covers(JoinedSheet sheet, BlockState state, Direction face)
    {
        DirectionAxis axis = AxisOf(state);
        if (face.Axis == axis || !HasSides)
            return sheet == _casing && (face.Axis != axis || IsClosedEnd(state, face));
        bool isUpright = axis == DirectionAxis.X || axis == DirectionAxis.Z && face.Axis == DirectionAxis.X;
        return sheet == (isUpright ? _upright : _level);
    }

    protected override bool Joins(BlockModelContext context, BlockState other, BlockPos beside, Direction face,
        Direction across, Direction along)
    {
        DirectionAxis axis = AxisOf(context.State);
        if (face.Axis == axis || !HasSides)
            return base.Joins(context, other, beside, face, across, along);
        if (other.GetBlock() == context.State.GetBlock() && AxisOf(other) == axis)
            return true;
        BlockState over = context.View.GetBlockState(beside.Relative(face));
        return over.GetBlock() is KineticBlock { Cog: CogSize.Large } && AxisOf(over) == axis;
    }

    protected override bool FlipsAcross(BlockState state, Direction face)
    {
        DirectionAxis axis = AxisOf(state);
        if (HasSides && (axis == DirectionAxis.Y && face.Axis != DirectionAxis.Y ||
                         axis == DirectionAxis.Z && face == Direction.Down))
            return true;
        return IsTurned(axis, face);
    }

    protected override bool FlipsAlong(BlockState state, Direction face)
    {
        DirectionAxis axis = AxisOf(state);
        return HasSides && axis == DirectionAxis.X && face.Axis == DirectionAxis.Z
            ? face != Direction.South
            : IsTurned(axis, face);
    }

    private static bool IsTurned(DirectionAxis axis, Direction face)
    {
        return axis != DirectionAxis.Y && face.Axis != DirectionAxis.Y &&
               face.AxisDirection == AxisDirection.Positive;
    }

    private static bool IsClosedEnd(BlockState state, Direction face)
    {
        return face.Axis == AxisOf(state) && !((KineticBlock)state.GetBlock()).HasShaftTowards(state, face);
    }

    private static DirectionAxis AxisOf(BlockState state)
    {
        return ((KineticBlock)state.GetBlock()).GetRotationAxis(state);
    }
}
