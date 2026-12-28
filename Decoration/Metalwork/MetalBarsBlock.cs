using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration.Metalwork;

public sealed class MetalBarsBlock : ThinFenceBlock
{
    public MetalBarsBlock() : base("", "", Material.Metal, true)
    {
    }

    public override bool ShouldRenderFace(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        BlockState beside = levelSource.GetBlockState(pos.Relative(direction));
        return beside.GetBlock() != this && !beside.IsSolidRender();
    }
}
