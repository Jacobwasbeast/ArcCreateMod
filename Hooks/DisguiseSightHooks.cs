using Arc;
using ArcCreate.Equipment.Cardboard;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Brain;

namespace ArcCreate.Hooks;

[Mixin(typeof(BehaviorUtils))]
public static class DisguiseSightHooks
{
    [Inject("GetVisibilityPercent", At.Return)]
    public static void Hide(LivingEntity target, Entity looker, ref CallbackInfo ci, ref double result)
    {
        if (CardboardDisguise.IsHiding(target))
            result = 0.0;
    }
}
