using ConsolesForever.Entities;
using ConsolesForever.Entities.Decoration;
using ConsolesForever.Items;

namespace ArcCreate.Schematics.Requirements;

internal static class EntityCosts
{
    internal static ItemRequirement Of(Entity entity)
    {
        return entity switch
        {
            IPrintableEntity printable => printable.GetCost(),
            ItemFrame frame => ItemRequirement.Of(Items.ItemFrame).And(ItemRequirement.Exactly(frame.GetItem())),
            ArmorStand stand => GetStandCost(stand),
            _ => ItemRequirement.Invalid
        };
    }

    private static ItemRequirement GetStandCost(ArmorStand stand)
    {
        ItemRequirement cost = ItemRequirement.Of(Items.ArmorStand);
        foreach (EquipmentSlot slot in EquipmentSlot.Slots)
            cost = cost.And(ItemRequirement.Exactly(stand.GetItemSlot(slot)));
        return cost;
    }
}
