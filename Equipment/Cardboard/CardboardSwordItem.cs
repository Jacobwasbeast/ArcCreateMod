using ArcCreate.Materials;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;

namespace ArcCreate.Equipment.Cardboard;

public sealed class CardboardSwordItem : SwordItem
{
    private const int CardboardOrdinal = 100;

    public CardboardSwordItem() : base(new ItemTier(0, 0, 1.0f, 2.0f, 1, CardboardOrdinal))
    {
    }

    public override bool IsValidRepairItem(ItemInstance itemInstance, ItemInstance repairItem)
    {
        return repairItem.GetItem() == CreateMaterials.Cardboard;
    }
}
