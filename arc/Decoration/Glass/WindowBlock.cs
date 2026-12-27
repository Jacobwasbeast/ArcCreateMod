using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration.Glass;

public sealed class WindowBlock : FramedGlassBlock
{
    private readonly bool _isTinted;

    public WindowBlock(bool isTinted)
    {
        _isTinted = isTinted;
    }

    public override int GetRenderLayer() => _isTinted ? RenderLayers.Translucent : RenderLayers.Solid;

    public override bool ShouldRenderFace(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        Block beside = levelSource.GetBlockState(pos.Relative(direction)).GetBlock();
        if (beside != this && beside is FramedGlassBlock)
            return _isTinted || direction.Axis == DirectionAxis.Y;
        return base.ShouldRenderFace(state, levelSource, pos, direction);
    }
}
