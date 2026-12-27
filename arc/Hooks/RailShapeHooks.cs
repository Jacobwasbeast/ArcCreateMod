using Arc;
using ArcCreate.Rails;
using ConsolesForever.Blocks.Transport;

namespace ArcCreate.Hooks;

[Mixin(typeof(BaseRailBlockRail))]
public static class RailShapeHooks
{
    [Inject("ConnectTo", At.Head)]
    public static void KeepShape(BaseRailBlockRail self, BaseRailBlockRail rail, ref CallbackInfo ci)
    {
        if (self.Block is ICartRail { KeepsShape: true })
            ci.Cancel();
    }
}
