using Arc;
using ArcCreate.Equipment.Cardboard;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Mobs;

namespace ArcCreate.Hooks;

[Mixin(typeof(TargetGoal))]
public static class DisguiseTargetHooks
{
    [Inject("CanAttack(Mob, LivingEntity, bool, bool)", At.Return)]
    public static void Hide(Mob mob, LivingEntity target, bool allowInvulnerablePlayers, bool requireSight,
        ref CallbackInfo ci, ref bool result)
    {
        if (result && CardboardDisguise.IsOutOfSight(target, mob))
            result = false;
    }
}
