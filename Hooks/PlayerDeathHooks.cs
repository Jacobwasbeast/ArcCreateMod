using Arc;
using ArcCreate.Redstone.DisplayLinks;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Server.Players;

namespace ArcCreate.Hooks;

[Mixin(typeof(ServerPlayer))]
public static class PlayerDeathHooks
{
    [Inject("Die", At.Return)]
    public static void Count(ServerPlayer self, DamageSource source, ref CallbackInfo ci) => DeathTally.Count(self);
}
