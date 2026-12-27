using ArcCreate.Equipment.Backtanks;
using ConsolesForever.Blocks;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;

namespace ArcCreate.Equipment.Diving;

internal static class DivingSuit
{
    private const int TicksPerAir = 20;

    internal static ItemInstance FindSupply(LivingEntity wearer)
    {
        ItemInstance helmet = DivingHelmetItem.FindWorn(wearer);
        if (helmet.IsEmpty())
            return ItemInstance.Empty;
        bool inLava = wearer.IsInLava();
        if (inLava ? !helmet.GetItem().IsFireResistant : wearer.CanBreathe())
            return ItemInstance.Empty;
        ItemInstance tank = AirTank.FindWorn(wearer);
        return inLava && !tank.GetItem().IsFireResistant ? ItemInstance.Empty : tank;
    }

    internal static bool Breathe(LivingEntity wearer, bool breathes)
    {
        ItemInstance tank = FindSupply(wearer);
        if (tank.IsEmpty())
            return breathes;
        if (wearer.Level.GetGameTime() % TicksPerAir == 0)
            AirTank.Consume(wearer, tank, 1);
        if (wearer.IsInLava())
            return breathes;
        wearer.SetAirSupply(wearer.GetMaxAirSupply());
        return true;
    }

    internal static bool ResistsFire(LivingEntity wearer)
    {
        return AirTank.FindWorn(wearer).GetItem().IsFireResistant &&
               DivingHelmetItem.FindWorn(wearer).GetItem().IsFireResistant && ResistsFire(wearer, EquipmentSlot.Legs) &&
               ResistsFire(wearer, EquipmentSlot.Feet);
    }

    internal static bool IsHeadInLava(LivingEntity wearer) => wearer.IsUnderLiquid(Material.Lava);

    private static bool ResistsFire(LivingEntity wearer, EquipmentSlot slot)
    {
        return wearer.GetItemSlot(slot).GetItem() is ArmorItem { IsFireResistant: true };
    }
}
