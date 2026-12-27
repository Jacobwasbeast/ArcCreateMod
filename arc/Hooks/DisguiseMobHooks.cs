using Arc;
using ArcCreate.Equipment.Cardboard;
using ConsolesForever.Entities.Mobs;

namespace ArcCreate.Hooks;

[Mixin(typeof(Mob))]
public static class DisguiseMobHooks
{
    [Inject("Tick", At.Head)]
    public static void LoseTarget(Mob self, ref CallbackInfo ci) => CardboardDisguise.Forget(self);
}
