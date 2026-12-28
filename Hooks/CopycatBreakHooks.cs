using Arc;
using ArcCreate.Decoration.Copycats;
using ArcCreate.Rendering.Copycats;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Hooks;

[Mixin(typeof(LevelEventEffects))]
public static class CopycatBreakHooks
{
    [Redirect("Play", "Block::StateById")]
    public static BlockState BreakLikeMaterial(int stateId, LevelRenderer levelRenderer, Player player, int type,
        BlockPos pos, int data)
    {
        BlockState state = Block.StateById(stateId);
        return state.GetBlock() is CopycatBlock
            ? CopycatLooks.GetMaterial(levelRenderer.Minecraft.Level, pos)
            : state;
    }
}
