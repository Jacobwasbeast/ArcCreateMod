using Arc;
using ArcCreate.Carts;
using ConsolesForever.Entities.Vehicles;

namespace ArcCreate.Hooks;

[Mixin(typeof(Minecart))]
public static class CartTickHooks
{
    [Inject("Tick", At.Return)]
    public static void Finish(Minecart self, ref CallbackInfo ci)
    {
        if (!self.Level.IsClientSide)
            CartHolds.Find(self)?.Keep(self);
    }
}
