using Arc;
using ArcCreate.Equipment.Diving;
using ConsolesForever.Entities;

namespace ArcCreate.Hooks;

[Mixin(typeof(LivingEntity))]
public static class DivingHooks
{
    [ModifyValue("BaseTick", "LivingEntity::CanBreathe")]
    public static bool BreatheTank(bool breathes, LivingEntity self) => DivingSuit.Breathe(self, breathes);

    [Inject("Tick", At.Head)]
    public static void Sink(LivingEntity self, ref CallbackInfo ci) => DivingBootsItem.Sink(self);

    [Inject("Travel", At.Invoke, Target = "Entity::Move", From = "Entity::IsInLava", Ordinal = 0, After = true)]
    public static void Wade(LivingEntity self, float xxa, float yya, float zza, ref CallbackInfo ci)
    {
        DivingBootsItem.WadeThroughLava(self);
    }
}
