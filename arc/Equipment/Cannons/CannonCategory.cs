using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments.Categories;

namespace ArcCreate.Equipment.Cannons;

public sealed class CannonCategory : EnchantmentCategory
{
    public override bool CanEnchant(Item item) => item is PotatoCannonItem;
}
