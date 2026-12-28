using Arc;
using ArcCreate.Decoration.Copycats;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcCreate.Hooks;

[Mixin(typeof(Entity))]
public static class CopycatStepHooks
{
    [Inject("PlayStepSound", At.Head)]
    public static void SoundLikeMaterial(Entity self, BlockPos pos, Block block, ref CallbackInfo ci)
    {
        if (block is not CopycatBlock)
            return;
        self.PlayStepSound(pos, CopycatMaterials.Get(self.Level, pos).GetBlock());
        ci.Cancel();
    }
}
