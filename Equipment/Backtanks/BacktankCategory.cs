using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments.Categories;

namespace ArcCreate.Equipment.Backtanks;

public sealed class BacktankCategory : EnchantmentCategory
{
    public override bool CanEnchant(Item item) => item is BacktankItem;
}
