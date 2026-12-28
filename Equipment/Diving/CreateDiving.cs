using Arc.Api.Enchanting;
using Arc.Api.Util;
using ArcCreate.Materials;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;
using GameItems = ConsolesForever.Items.Items;

namespace ArcCreate.Equipment.Diving;

internal static class CreateDiving
{
    internal static void Register()
    {
        LavaFooting.Register();
        CreateRegistry.AddItem("copper_diving_helmet",
            new DivingHelmetItem(EquipmentMaterials.Copper, () => CreateMaterials.CopperIngot));
        CreateRegistry.AddItem("netherite_diving_helmet",
            new DivingHelmetItem(EquipmentMaterials.Netherite, () => GameItems.NetheriteIngot).FireResistant());
        CreateRegistry.AddItem("copper_diving_boots",
            new DivingBootsItem(EquipmentMaterials.Copper, () => CreateMaterials.CopperIngot));
        CreateRegistry.AddItem("netherite_diving_boots",
            new DivingBootsItem(EquipmentMaterials.Netherite, () => GameItems.NetheriteIngot).FireResistant());
        EnchantmentEvents.AllowEnchanting.Register(RefuseBuiltIn);
    }

    private static TriState RefuseBuiltIn(Enchantment enchantment, ItemInstance stack, EnchantingContext context)
    {
        return enchantment == Enchantments.AquaAffinity && stack.GetItem() is DivingHelmetItem
            ? TriState.False
            : TriState.Default;
    }
}
