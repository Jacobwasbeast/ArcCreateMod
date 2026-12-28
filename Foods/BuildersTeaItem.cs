using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Food;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcCreate.Foods;

public sealed class BuildersTeaItem : FoodItem
{
    private const int Hunger = 1;
    private const float Saturation = 0.6f;
    private const int MostStacked = 16;
    private const int DrinkTime = 42;
    private const int HasteTime = 3 * 60 * 20;

    public BuildersTeaItem() : base(Hunger, Saturation, false)
    {
        SetMaxStackSize(MostStacked);
        CanAlwaysEat = true;
        EatEffect = new MobEffectInstance(MobEffects.DigSpeed, HasteTime, 0, false, false);
        EffectProbability = 1.0f;
    }

    public override ItemInstance FinishUsingItem(ItemInstance itemInstance, Level level, LivingEntity entity)
    {
        base.FinishUsingItem(itemInstance, level, entity);
        if (entity is Player { Abilities.Instabuild: true })
            return itemInstance;
        var bottle = new ItemInstance(Items.GlassBottle);
        if (itemInstance.IsEmpty())
            return bottle;
        if (!level.IsClientSide && entity is Player player)
            player.Inventory.PlaceItemBackInInventory(level, bottle);
        return itemInstance;
    }

    public override int GetUseDuration(ItemInstance itemInstance) => DrinkTime;

    public override int GetUseAnimation(ItemInstance itemInstance) => (int)UseAnim.Drink;

    public override SoundEvent GetEatingSound() => SoundEvents.GenericDrink;

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData)
    {
        return CanEat(tooltipData.Player) ? StringId.TooltipsDrink : null;
    }
}
