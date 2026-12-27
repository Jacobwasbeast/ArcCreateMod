using Arc;
using ArcCreate.Contraptions.Mounted;
using ConsolesForever.Entities.Vehicles;

namespace ArcCreate.Hooks;

[Mixin(typeof(Minecart))]
public static class CartActivatorHooks
{
    private const int HurtTicks = 10;
    private const float Damage = 50.0f;

    [Inject("ActivateMinecart", At.Return)]
    public static void DropContraption(Minecart self, int x, int y, int z, bool powered, ref CallbackInfo ci)
    {
        if (!powered || CartContraptionEntity.FindOn(self) == null)
            return;
        self.EjectPassengers();
        if (self.GetHurtTime() != 0)
            return;
        self.SetHurtDir(-self.GetHurtDir());
        self.SetHurtTime(HurtTicks);
        self.SetDamage(Damage);
        self.MarkHurt();
    }
}
