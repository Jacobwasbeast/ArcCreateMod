using ConsolesForever.Items.Combat;
using ConsolesForever.Sounds;

namespace ArcCreate.Equipment;

internal static class EquipmentMaterials
{
    private const int CopperDurability = 7;
    private const int CopperEnchanting = 7;

    internal static ArmorMaterial Copper { get; } = new(CreateMod.Id + ":copper_diving", CopperDurability,
        new[] { 1, 3, 4, 2 }, CopperEnchanting, SoundEvents.ArmorEquipGold, 0.0f, 0.0f);

    internal static ArmorMaterial Netherite { get; } = new(CreateMod.Id + ":netherite_diving", 37,
        new[] { 3, 6, 8, 3 }, 15, SoundEvents.ArmorEquipNetherite, 3.0f, 0.1f);

    internal static ArmorMaterial Cardboard { get; } = new(CreateMod.Id + ":cardboard", 4, new[] { 1, 1, 1, 1 }, 4,
        SoundEvents.ArmorEquipLeather, 0.0f, 0.0f);
}
