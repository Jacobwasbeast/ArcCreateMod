using Arc;
using ArcCreate.Decoration.Copycats;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;

namespace ArcCreate.Hooks;

[Mixin(typeof(MultiPlayerGameMode))]
public static class CopycatMiningHooks
{
    [Redirect("ContinueDestroyBlock", "BlockState::GetBlock")]
    public static Block SoundLikeMaterial(BlockState state, MultiPlayerGameMode self, BlockPos pos, Direction direction)
    {
        Block block = state.GetBlock();
        return block is CopycatBlock ? CopycatMaterials.Get(self.Minecraft.Level, pos).GetBlock() : block;
    }
}
