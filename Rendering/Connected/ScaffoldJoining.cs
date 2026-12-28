using System;
using Arc.Api.Client.Models;
using ArcCreate.Decoration.Metalwork;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Connected;

internal sealed class ScaffoldJoining : TextureJoining
{
    private readonly JoinedSheet[] _sheets;
    private readonly JoinedSheet _casing;

    internal ScaffoldJoining(string metal, JoinedSheet casing)
    {
        string side = "scaffold/" + metal + "_scaffold";
        _casing = casing;
        _sheets = new[]
        {
            new JoinedSheet(TileLayout.Horizontal, side), new JoinedSheet(TileLayout.Horizontal, side + "_inside"),
            casing
        };
    }

    internal override ReadOnlySpan<JoinedSheet> GetSheets(int look) => _sheets;

    internal override bool Covers(JoinedSheet sheet, BlockState state, Direction face)
    {
        return sheet == _casing == (face.Axis == DirectionAxis.Y);
    }

    protected override bool Matches(BlockState state, BlockState other, Direction face)
    {
        return state.GetBlock() == other.GetBlock() && MetalScaffoldBlock.IsHanging(state) &&
               MetalScaffoldBlock.IsHanging(other);
    }

    protected override bool IsCovered(BlockModelContext context, BlockPos beside, Direction face)
    {
        return face.Axis == DirectionAxis.Y && base.IsCovered(context, beside, face);
    }
}
