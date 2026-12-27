using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;

namespace ArcCreate.Equipment.Backtanks;

public sealed class CapacityEnchantment : Enchantment
{
    private const int CostPerLevel = 15;
    private const int CostSpread = 30;

    public CapacityEnchantment() : base(Rarity.Common, new BacktankCategory(), new[] { EquipmentSlot.Mainhand })
    {
    }

    public override int GetMaxLevel() => 3;

    public override int GetMinCost(int level) => level * CostPerLevel;

    public override int GetMaxCost(int level) => GetMinCost(level) + CostSpread;
}
