using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Items;

namespace ArcCreate.Equipment.Cannons.Hits;

internal sealed class CureHit : IEntityHit
{
    private const int LeastTicks = 3600;
    private const int ExtraTicks = 2401;

    private static readonly FoodHit s_otherwise = new();

    public bool Strike(ItemInstance ammo, Entity target)
    {
        if (target is not ZombieVillager villager || !villager.HasEffect(MobEffects.Weakness))
            return s_otherwise.Strike(ammo, target);
        if (villager.Level.IsClientSide)
            return false;
        villager.StartConverting("", villager.Random.NextInt(ExtraTicks) + LeastTicks);
        return true;
    }
}
