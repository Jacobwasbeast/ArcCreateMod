using ArcCreate.Decoration.Copycats;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Copycats;

internal sealed class CopycatView : ShiftedLevelSource
{
    private readonly CopycatBlock _copycat;
    private readonly BlockState _state;
    private readonly BlockPos _pos;

    internal CopycatView(LevelSource source, CopycatBlock copycat, BlockState state, BlockPos pos) : base(source, 0, 0)
    {
        _copycat = copycat;
        _state = state;
        _pos = pos;
    }

    public override int GetWorldOffsetX() => Source.GetWorldOffsetX();

    public override int GetWorldOffsetZ() => Source.GetWorldOffsetZ();

    public override BlockState GetBlockState(BlockPos pos)
    {
        BlockState state = Source.GetBlockState(pos);
        return _copycat.CanJoin(_state, state, _pos, pos) ? state : Blocks.Air.DefaultBlockState;
    }

    public override Block GetBlock(BlockPos pos) => GetBlockState(pos).GetBlock();

    public override bool IsSolidRender(BlockPos pos)
    {
        BlockState state = GetBlockState(pos);
        return state.GetBlock().IsSolidRender(state);
    }

    public override bool IsEmptyBlock(BlockPos pos) => GetBlock(pos) == Blocks.Air;
}
