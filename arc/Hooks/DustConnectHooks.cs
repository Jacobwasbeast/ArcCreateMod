using Arc;
using ArcCreate.Decoration.Displays;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Hooks;

[Mixin(typeof(RedStoneWireBlock))]
public static class DustConnectHooks
{
    [Inject("ShouldConnectTo", At.Return)]
    public static void ConnectToTubes(BlockState state, Direction direction, ref CallbackInfo ci, ref bool result)
    {
        result |= direction != null && state.GetBlock() is NixieTubeBlock;
    }
}
