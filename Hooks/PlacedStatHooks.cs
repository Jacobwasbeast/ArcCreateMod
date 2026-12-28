using Arc;
using ConsolesForever.Stats;

namespace ArcCreate.Hooks;

[Mixin(typeof(CommonStats))]
public static class PlacedStatHooks
{
    [Inject("GetBlocksPlaced", At.Head)]
    public static void Skip(CommonStats self, int blockId, ref CallbackInfo ci, ref Stat result)
    {
        if (blockId < Stats.BlockPlacedStats.Length)
            return;
        result = null;
        ci.Cancel();
    }
}
