using Arc;
using ArcCreate.Carts.Couplings;
using ArcCreate.Contraptions;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Vehicles;

namespace ArcCreate.Hooks;

[Mixin(typeof(Entity))]
public static class CartBoardHooks
{
    [Inject("StartRiding(Entity,bool)", At.Head)]
    public static void KeepOff(Entity self, Entity vehicle, bool force, ref CallbackInfo ci, ref bool result)
    {
        if (vehicle is not Minecart cart || self is ContraptionEntity || cart.Level.IsClientSide ||
            CoupledCarts.FindLinks(cart) is not { IsOnContraption: true })
            return;
        result = false;
        ci.Cancel();
    }
}
