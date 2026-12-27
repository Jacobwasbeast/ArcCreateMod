using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration.Glass;

public sealed class WindowPaneBlock : ThinFenceBlock
{
    private readonly bool _isTinted;

    public WindowPaneBlock(bool isTinted) : base("", "", Material.Glass)
    {
        _isTinted = isTinted;
    }

    public override int GetRenderLayer() => _isTinted ? RenderLayers.Translucent : RenderLayers.Solid;

    public override bool ShouldRenderFace(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        BlockPos besidePos = pos.Relative(direction);
        BlockState beside = levelSource.GetBlockState(besidePos);
        if (beside.GetBlock() != this)
            return !beside.IsSolidRender();
        return direction.Axis == DirectionAxis.Y &&
               FillVirtualBlockStateProperties(beside, levelSource, besidePos) !=
               FillVirtualBlockStateProperties(state, levelSource, pos);
    }
}
