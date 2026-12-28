using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;

namespace ArcCreate.Equipment.Cannons;

public sealed class RecoveryEnchantment : Enchantment
{
    private const int CostPerLevel = 15;
    private const int CostSpread = 30;

    public RecoveryEnchantment() : base(Rarity.Common, new CannonCategory(), new[] { EquipmentSlot.Mainhand })
    {
    }

    public override int GetMaxLevel() => 3;

    public override int GetMinCost(int level) => level * CostPerLevel;

    public override int GetMaxCost(int level) => GetMinCost(level) + CostSpread;
}
