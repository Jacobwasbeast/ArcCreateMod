using Arc;
using ArcCreate.Equipment.Diving;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Hooks;

[Mixin(typeof(Entity))]
public static class DivingEntityHooks
{
    [Inject("IsFireImmune", At.Return)]
    public static void ResistInSuit(Entity self, ref CallbackInfo ci, ref bool result)
    {
        result = result || self is LivingEntity wearer && DivingSuit.ResistsFire(wearer);
    }

    [Inject("StartSwimming", At.Head)]
    public static void StayUpright(Entity self, ref CallbackInfo ci)
    {
        if (self is Player player && DivingBootsItem.IsWornBy(player))
            ci.Cancel();
    }
}
