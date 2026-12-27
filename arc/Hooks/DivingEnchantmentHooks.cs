using Arc;
using ArcCreate.Equipment.Diving;
using ConsolesForever.Entities;
using ConsolesForever.Items.Enchantments;

namespace ArcCreate.Hooks;

[Mixin(typeof(EnchantmentHelper))]
public static class DivingEnchantmentHooks
{
    [Inject("HasAquaAffinity", At.Return)]
    public static void MineInHelmet(LivingEntity entity, ref CallbackInfo ci, ref bool result)
    {
        result = result || !DivingHelmetItem.FindWorn(entity).IsEmpty();
    }
}
