using System;
using Arc.Api.Client.Models;
using ArcCreate.Rendering.Copycats;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Connected;

internal abstract class TextureJoining
{
    internal virtual int Looks => 1;

    internal abstract ReadOnlySpan<JoinedSheet> GetSheets(int look);

    internal abstract bool Covers(JoinedSheet sheet, BlockState state, Direction face);

    internal virtual TileJoins Find(BlockModelContext context, Direction face, bool hasCorners)
    {
        Direction right = GetRight(context.State, face);
        Direction up = GetUp(context.State, face);
        if (face.AxisDirection == AxisDirection.Positive)
            right = right.GetOpposite();
        if (face == Direction.Down)
        {
            up = up.GetOpposite();
            right = right.GetOpposite();
        }

        if (FlipsAcross(context.State, face))
            right = right.GetOpposite();
        if (FlipsAlong(context.State, face))
            up = up.GetOpposite();
        Direction left = right.GetOpposite();
        Direction down = up.GetOpposite();
        TileJoins joins = Test(context, face, null, up, TileJoins.Up) |
                          Test(context, face, null, down, TileJoins.Down) |
                          Test(context, face, left, null, TileJoins.Left) |
                          Test(context, face, right, null, TileJoins.Right);
        if (!hasCorners)
            return joins;
        if ((joins & TileJoins.Up) != 0)
            joins |= TestCorner(context, face, left, up, joins & TileJoins.Left, TileJoins.UpLeft) |
                     TestCorner(context, face, right, up, joins & TileJoins.Right, TileJoins.UpRight);
        if ((joins & TileJoins.Down) != 0)
            joins |= TestCorner(context, face, left, down, joins & TileJoins.Left, TileJoins.DownLeft) |
                     TestCorner(context, face, right, down, joins & TileJoins.Right, TileJoins.DownRight);
        return joins;
    }

    protected virtual bool Joins(BlockModelContext context, BlockState other, BlockPos beside, Direction face,
        Direction across, Direction along)
    {
        return Matches(context.State, other, face) && !IsCovered(context, beside, face);
    }

    protected virtual bool Matches(BlockState state, BlockState other, Direction face)
    {
        return state.GetBlock() == other.GetBlock();
    }

    protected virtual bool IsCovered(BlockModelContext context, BlockPos beside, Direction face)
    {
        BlockPos over = beside.Relative(face);
        BlockState cover = context.View.GetBlockState(over);
        return Matches(context.State, CopycatLooks.Resolve(context.View, over, face.GetOpposite(), context.Pos),
                   face) && cover.GetBlockFaceShape(context.View, over, face.GetOpposite()) == BlockFaceShape.Solid;
    }

    protected virtual Direction GetUp(BlockState state, Direction face)
    {
        return face.Axis == DirectionAxis.Y ? Direction.North : Direction.UP;
    }

    protected virtual Direction GetRight(BlockState state, Direction face)
    {
        return face.Axis == DirectionAxis.X ? Direction.South : Direction.West;
    }

    protected virtual bool FlipsAcross(BlockState state, Direction face) => false;

    protected virtual bool FlipsAlong(BlockState state, Direction face) => false;

    private TileJoins TestCorner(BlockModelContext context, Direction face, Direction across, Direction along,
        TileJoins side, TileJoins corner)
    {
        return side == TileJoins.None ? side : Test(context, face, across, along, corner);
    }

    private TileJoins Test(BlockModelContext context, Direction face, Direction across, Direction along,
        TileJoins joined)
    {
        BlockPos beside = context.Pos;
        if (across != null)
            beside = beside.Relative(across);
        if (along != null)
            beside = beside.Relative(along);
        BlockState other = CopycatLooks.Resolve(context.View, beside, face, context.Pos);
        return Joins(context, other, beside, face, across, along) ? joined : TileJoins.None;
    }
}
