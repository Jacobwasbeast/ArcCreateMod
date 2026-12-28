using System;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Connected;

internal class CasingJoining : SheetJoining
{
    private readonly JoinedSheet _casing;
    private readonly Func<BlockState, Direction, bool> _isCasing;

    internal CasingJoining(JoinedSheet casing, Func<BlockState, Direction, bool> isCasing = null) : base(casing)
    {
        _casing = casing;
        _isCasing = isCasing;
    }

    protected override bool Matches(BlockState state, BlockState other, Direction face)
    {
        return IsCasing(state, face) && JoinedTextures.Find(other.GetBlock()) is CasingJoining beside &&
               beside._casing == _casing && beside.IsCasing(other, face);
    }

    private bool IsCasing(BlockState state, Direction face) => _isCasing == null || _isCasing(state, face);
}
