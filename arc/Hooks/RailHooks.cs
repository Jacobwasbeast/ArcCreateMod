using Arc;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Transport;

namespace ArcCreate.Hooks;

[Mixin(typeof(BaseRailBlock))]
public static class RailHooks
{
    [Inject("IsRail(Block)", At.Head)]
    public static void AcceptRails(Block block, ref CallbackInfo ci, ref bool result)
    {
        if (block is not BaseRailBlock)
            return;
        result = true;
        ci.Cancel();
    }
}
