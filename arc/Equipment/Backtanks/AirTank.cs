using System;
using ArcCreate.Notices;
using ArcCreate.Settings.Server;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Nbt;

namespace ArcCreate.Equipment.Backtanks;

internal static class AirTank
{
    internal const string AirTag = "Air";
    private const float LowShare = 0.1f;
    private const float DepletedLevel = 1.0f;
    private const float WarningPitch = 1.25f;
    private const float HissStrength = 0.5f;

    internal static ItemInstance FindWorn(LivingEntity wearer)
    {
        ItemInstance worn = wearer.GetItemSlot(EquipmentSlot.Chest);
        return worn.GetItem() is BacktankItem && GetAir(worn) > 0 ? worn : ItemInstance.Empty;
    }

    internal static int GetCapacity(ItemInstance tank)
    {
        return EquipmentSettings.BacktankAir.Value + EquipmentSettings.AirPerLevel.Value *
            EnchantmentHelper.GetItemEnchantmentLevel(CreateBacktanks.Capacity, tank);
    }

    internal static int GetAir(ItemInstance tank)
    {
        return tank.Tag == null ? 0 : Math.Min(tank.Tag.GetInt(AirTag), GetCapacity(tank));
    }

    internal static void SetAir(ItemInstance tank, int air)
    {
        CompoundTag tag = tank.Tag;
        if (tag == null)
            tank.SetTag(tag = new CompoundTag());
        tag.PutInt(AirTag, air);
    }

    internal static float GetFill(ItemInstance tank)
    {
        return Math.Clamp(GetAir(tank) / (float)GetCapacity(tank), 0.0f, 1.0f);
    }

    internal static void Consume(LivingEntity wearer, ItemInstance tank, int amount)
    {
        int before = GetAir(tank);
        int after = Math.Max(before - amount, 0);
        SetAir(tank, after);
        if (wearer is not Player player || player.Level.IsClientSide)
            return;
        Warn(player, before, after, GetCapacity(tank) * LowShare, "create.backtank.low");
        Warn(player, before, after, DepletedLevel, "create.backtank.depleted");
    }

    internal static bool TryPower(Player player, IAirTool tool)
    {
        if (player.IsCreative())
            return true;
        ItemInstance tank = FindWorn(player);
        if (tank.IsEmpty())
            return false;
        if (tool.UsesPerTank > 0)
            Consume(player, tank, Math.Max(EquipmentSettings.BacktankAir.Value / tool.UsesPerTank, 1));
        return true;
    }

    private static void Warn(Player player, int before, int after, float threshold, string key)
    {
        if (after > threshold || before <= threshold)
            return;
        EquipmentSounds.Deny(player.Level, new BlockPos(player), 1.0f, WarningPitch);
        EquipmentSounds.Hiss(player, HissStrength, HissStrength);
        PlayerNotice.Tell(player, key);
    }
}
