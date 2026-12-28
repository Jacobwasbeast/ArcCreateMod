using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Items.Food;

namespace ArcCreate.Equipment.Cannons.Hits;

internal sealed class FoodHit : IEntityHit
{
    public bool Strike(ItemInstance ammo, Entity target)
    {
        if (!target.Level.IsClientSide && target is LivingEntity living && ammo.GetItem() is FoodItem food)
            food.AddEatEffect(ammo, living.Level, living);
        return true;
    }
}
