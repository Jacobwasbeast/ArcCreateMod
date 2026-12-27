using System;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Movement;

internal sealed class SupportedMovement : BrittleMovement
{
    private readonly Func<BlockState, Direction> _findSupport;

    internal SupportedMovement(Func<BlockState, Direction> findSupport)
    {
        _findSupport = findSupport;
    }

    public override bool IsAttachedTowards(Level level, BlockPos pos, BlockState state, Direction side)
    {
        return side == _findSupport(state);
    }
}
