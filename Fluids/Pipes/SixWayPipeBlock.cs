using System;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Fluids.Pipes;

public abstract class SixWayPipeBlock : BasePipeBlock
{
    private static readonly BooleanProperty[] s_open =
    {
        new("down"), new("up"), new("north"), new("south"), new("west"), new("east")
    };

    protected SixWayPipeBlock()
    {
        StoresAllStates = true;
        DerivedInit();
        BlockState state = StateDefinition.Any();
        foreach (BooleanProperty open in s_open)
            state = state.SetValue(open, false);
        RegisterDefaultState(state);
    }

    public sealed override bool IsOpenAt(BlockState state, Direction side) => state.GetValue(s_open[side.Data3D]);

    internal static BlockState Open(BlockState state, Direction side, bool isOpen = true)
    {
        return state.SetValue(s_open[side.Data3D], isOpen);
    }

    internal BlockState CopyOpen(BlockState from)
    {
        BlockState copy = DefaultBlockState;
        foreach (Direction side in Direction.Values)
            copy = Open(copy, side, PipeSearch.IsOpenAt(from, side));
        return copy;
    }

    internal BlockState Move(BlockState state, Func<Direction, Direction> turn)
    {
        BlockState moved = state;
        foreach (Direction side in Direction.Values)
            moved = Open(moved, turn(side), IsOpenAt(state, side));
        return moved;
    }

    public override BlockState Rotate(BlockState state, Rotation rotation) => Move(state, rotation.Rotate);

    public override BlockState Mirror(BlockState state, Mirror mirror) => Move(state, mirror.Apply);

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, Array.ConvertAll<BooleanProperty, Property>(s_open, open => open),
            (uint)s_open.Length);
    }
}
