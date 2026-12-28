using ArcCreate.Materials;
using ConsolesForever.Entities;

namespace ArcCreate.Equipment.Cardboard;

public sealed class CardboardArmorItem : WornItem
{
    public CardboardArmorItem(EquipmentSlot slot)
        : base(EquipmentMaterials.Cardboard, slot, () => CreateMaterials.Cardboard)
    {
    }
}
