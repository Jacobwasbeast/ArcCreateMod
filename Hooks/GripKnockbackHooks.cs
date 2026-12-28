using Arc;
using ArcCreate.Equipment.Grips;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;

namespace ArcCreate.Hooks;

[Mixin(typeof(LivingEntity))]
public static class GripKnockbackHooks
{
    [ModifyArgument("Hurt", "LivingEntity::Knockback", 1)]
    public static float PushFurther(float strength, LivingEntity self, DamageSource source, float amount)
    {
        return ExtendoGripItem.GetKnockback(source, strength);
    }
}
