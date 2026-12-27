using Arc;
using ArcCreate.Redstone;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Hooks;

[Mixin(typeof(RedStoneWireBlock))]
public static class DustConnectHooks
{
    [Inject("ShouldConnectTo", At.Return)]
    public static void ConnectToFixtures(BlockState state, Direction direction, ref CallbackInfo ci, ref bool result)
    {
        if (direction != null && state.GetBlock() is IDustFixture fixture)
            result = fixture.ConnectsToDust(state, direction);
    }
}
