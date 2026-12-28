using Arc;
using ArcCreate.Redstone.Diodes;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Blocks.States;

namespace ArcCreate.Hooks;

[Mixin(typeof(DiodeBlock))]
public static class DiodeHooks
{
    [Inject("IsDiode", At.Return)]
    public static void CountGates(BlockState state, ref CallbackInfo ci, ref bool result)
    {
        result |= state.GetBlock() is GateBlock;
    }
}
