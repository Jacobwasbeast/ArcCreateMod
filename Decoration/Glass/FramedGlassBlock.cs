using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building.Glass;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration.Glass;

public class FramedGlassBlock : GlassBlock
{
    public FramedGlassBlock() : base(Material.Glass, false)
    {
    }

    public override bool ShouldRenderFace(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        return levelSource.GetBlockState(pos.Relative(direction)).GetBlock() is not FramedGlassBlock &&
               base.ShouldRenderFace(state, levelSource, pos, direction);
    }
}
