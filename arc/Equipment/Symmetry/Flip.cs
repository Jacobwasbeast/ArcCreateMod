using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Equipment.Symmetry;

internal sealed class Flip
{
    private readonly bool _isDiagonal;
    private readonly Mirror _mirror;

    private Flip(bool isDiagonal, Mirror mirror)
    {
        _isDiagonal = isDiagonal;
        _mirror = mirror;
    }

    internal static Flip AcrossX { get; } = new(false, Mirror.FrontBack);
    internal static Flip AcrossZ { get; } = new(false, Mirror.LeftRight);
    internal static Flip FirstDiagonal { get; } = new(true, Mirror.FrontBack);
    internal static Flip SecondDiagonal { get; } = new(true, Mirror.LeftRight);

    internal BlockState Apply(BlockState state)
    {
        if (_isDiagonal)
            state = state.GetBlock().Rotate(state, Rotation.Counterclockwise90);
        return state.GetBlock().Mirror(state, _mirror);
    }

    internal BlockPos Apply(BlockPos offset)
    {
        if (_isDiagonal)
            offset = new BlockPos(offset.Z, offset.Y, -offset.X);
        return _mirror == Mirror.FrontBack
            ? new BlockPos(-offset.X, offset.Y, offset.Z)
            : new BlockPos(offset.X, offset.Y, -offset.Z);
    }
}
