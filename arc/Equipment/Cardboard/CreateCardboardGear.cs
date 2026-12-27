using Arc.Api.Content;
using Arc.Api.Enchanting;
using Arc.Api.Event.Player;
using Arc.Api.Util;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Sounds;

namespace ArcCreate.Equipment.Cardboard;

internal static class CreateCardboardGear
{
    private const int BurnTicks = 1000;

    internal static Item Sword { get; private set; }
    internal static SoundEvent BonkSound { get; private set; }

    internal static void Register()
    {
        BonkSound = CreateRegistry.AddSound("cardboard_bonk");
        Sword = Add("cardboard_sword", new CardboardSwordItem());
        Add("cardboard_helmet", new CardboardArmorItem(EquipmentSlot.Head));
        Add("cardboard_chestplate", new CardboardArmorItem(EquipmentSlot.Chest));
        Add("cardboard_leggings", new CardboardArmorItem(EquipmentSlot.Legs));
        Add("cardboard_boots", new CardboardArmorItem(EquipmentSlot.Feet));
        AttackEntityCallback.Event.Register(CardboardBonk.HitEntity);
        AttackBlockCallback.Event.Register(CardboardBonk.HitBlock);
        EnchantmentEvents.AllowEnchanting.Register(AllowKnockback);
    }

    private static Item Add(string name, Item item)
    {
        FuelRegistry.Instance.Add(CreateRegistry.AddItem(name, item), BurnTicks);
        return item;
    }

    private static TriState AllowKnockback(Enchantment enchantment, ItemInstance stack, EnchantingContext context)
    {
        if (stack.GetItem() != Sword)
            return TriState.Default;
        return enchantment == Enchantments.Knockback ? TriState.True : TriState.False;
    }
}
