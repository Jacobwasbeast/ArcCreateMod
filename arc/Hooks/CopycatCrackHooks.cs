using Arc;
using ArcCreate.Decoration.Copycats;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Particles;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Hooks;

[Mixin(typeof(ParticleEngine))]
public static class CopycatCrackHooks
{
    [Redirect("Crack", "Block::FillVirtualBlockStateProperties")]
    public static BlockState CrackLikeMaterial(Block block, BlockState state, LevelSource level, BlockPos pos)
    {
        return block is CopycatBlock
            ? CopycatMaterials.Get(level, pos)
            : block.FillVirtualBlockStateProperties(state, level, pos);
    }
}
