using System;
using Arc.Api.Client.Models;
using ArcCreate.Materials;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Connected;

internal sealed class RoofJoining : TextureJoining
{
    private const int StraightStair = 0;
    private const int InnerLeftStair = 1;
    private const int InnerRightStair = 2;
    private const int OuterLeftStair = 3;
    private const double Tolerance = 1.0e-5;

    private readonly JoinedSheet[] _sheets;
    private readonly JoinedSheet _stairs;

    internal RoofJoining(string plain, string joined)
    {
        _stairs = new JoinedSheet(TileLayout.RoofStair, plain, joined);
        _sheets = new[] { new JoinedSheet(TileLayout.Roof, plain, joined), _stairs };
    }

    internal override ReadOnlySpan<JoinedSheet> GetSheets(int look) => _sheets;

    internal override bool Covers(JoinedSheet sheet, BlockState state, Direction face)
    {
        return face == Direction.UP && sheet == _stairs == IsUprightStair(state);
    }

    internal override TileJoins Find(BlockModelContext context, Direction face, bool hasCorners)
    {
        return IsUprightStair(context.State) ? FindStair(context.State) : base.Find(context, face, hasCorners);
    }

    protected override bool Joins(BlockModelContext context, BlockState other, BlockPos beside, Direction face,
        Direction across, Direction along)
    {
        LevelSource view = context.View;
        float top = FindTop(context.State, view, context.Pos);
        bool isSame = other.GetBlock().GetSoundType() == CreateSoundTypes.Copper &&
                      Math.Abs(top - FindTop(other, view, beside)) < Tolerance;
        if (isSame || IsHigher(context, beside))
            return true;
        if (across != null && along != null)
            return false;
        Direction outward = across ?? along;
        return IsHigher(context, context.Pos.Relative(outward.GetClockWise())) ||
               IsHigher(context, context.Pos.Relative(outward.GetCounterClockWise()));
    }

    private static bool IsUprightStair(BlockState state)
    {
        return state.GetBlock() is StairBlock && state.GetValue(StairBlock.Half) == StairBlockHalf.Bottom;
    }

    private static TileJoins FindStair(BlockState state)
    {
        int shape = state.GetValue(StairBlock.Shape).Id;
        Direction facing = state.GetValue(StairBlock.Facing);
        if (shape == OuterLeftStair || shape == InnerLeftStair)
            facing = facing.GetCounterClockWise();
        TileJoins joins = TileJoins.None;
        if (shape == InnerLeftStair || shape == InnerRightStair)
            joins |= TileJoins.Right;
        else if (shape != StraightStair)
            joins |= TileJoins.Up;
        if ((facing.Data2D & 2) != 0)
            joins |= TileJoins.Left;
        if ((facing.Data2D & 1) != 0)
            joins |= TileJoins.Down;
        return joins;
    }

    private static bool IsHigher(BlockModelContext context, BlockPos beside)
    {
        BlockState state = context.State;
        BlockState other = context.View.GetBlockState(beside);
        if (IsLowSlab(state))
        {
            return other.GetBlock() is SlabBlock && !IsLowSlab(other) ||
                   FindTop(other, context.View, beside) > FindTop(state, context.View, context.Pos) + Tolerance;
        }

        BlockPos above = beside.Above();
        return FindTop(context.View.GetBlockState(above), context.View, above) > 0.0f;
    }

    private static bool IsLowSlab(BlockState state)
    {
        return state.GetBlock() is SlabBlock slab && !slab.IsFullSize() &&
               state.GetValue(HalfSlabBlock.Type) == HalfSlabBlock.Bottom;
    }

    private static float FindTop(BlockState state, LevelSource view, BlockPos pos)
    {
        AABB box = state.GetClipAABB(view, pos);
        return box == null ? 0.0f : (float)box.MaxY;
    }
}
