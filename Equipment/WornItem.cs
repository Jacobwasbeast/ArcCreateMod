using System;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;

namespace ArcCreate.Equipment;

public abstract class WornItem : ArmorItem
{
    private readonly Func<Item> _repairedWith;

    protected WornItem(ArmorMaterial material, EquipmentSlot slot, Func<Item> repairedWith) : base(material, slot)
    {
        _repairedWith = repairedWith;
    }

    public override bool IsValidRepairItem(ItemInstance itemInstance, ItemInstance repairItem)
    {
        return repairItem.GetItem() == _repairedWith();
    }
}
