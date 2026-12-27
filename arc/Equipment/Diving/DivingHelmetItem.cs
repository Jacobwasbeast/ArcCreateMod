using System;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;

namespace ArcCreate.Equipment.Diving;

public sealed class DivingHelmetItem : WornItem
{
    public DivingHelmetItem(ArmorMaterial material, Func<Item> repairedWith)
        : base(material, EquipmentSlot.Head, repairedWith)
    {
    }

    internal static ItemInstance FindWorn(LivingEntity wearer)
    {
        ItemInstance worn = wearer.GetItemSlot(EquipmentSlot.Head);
        return worn.GetItem() is DivingHelmetItem ? worn : ItemInstance.Empty;
    }
}
