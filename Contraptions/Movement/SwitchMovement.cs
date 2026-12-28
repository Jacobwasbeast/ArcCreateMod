using System;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Movement;

internal sealed class SwitchMovement : BlockMovement
{
    private readonly Func<BlockState, Direction> _findSupport;
    private readonly Func<BlockState, BlockState> _release;

    internal SwitchMovement(Func<BlockState, Direction> findSupport, Func<BlockState, BlockState> release)
    {
        _findSupport = findSupport;
        _release = release;
    }

    public override bool IsBrittle(BlockState state) => true;

    public override bool IsAttachedTowards(Level level, BlockPos pos, BlockState state, Direction side)
    {
        return side == _findSupport(state);
    }

    public override BlockState Capture(Level level, BlockPos pos, BlockState state) => _release(state);
}
