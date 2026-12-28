using Arc;
using ArcCreate.Rails;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Vehicles;

namespace ArcCreate.Hooks;

[Mixin(typeof(Minecart))]
public static class CartRailHooks
{
    [Inject("MoveAlongTrack", At.Return)]
    public static void PassRail(Minecart self, BlockPos pos, BlockState state, ref CallbackInfo ci)
    {
        if (state.GetBlock() is ICartRail rail)
            rail.OnCartPassed(self.Level, pos, state, self);
    }
}
