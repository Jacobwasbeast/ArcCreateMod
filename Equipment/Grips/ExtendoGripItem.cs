using Arc.Api.Entity.Event;
using Arc.Api.Event.Player;
using ArcCreate.Equipment.Backtanks;
using ArcCreate.Settings.Server;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcCreate.Equipment.Grips;

public sealed class ExtendoGripItem : Item, IAirTool
{
    private const int Durability = 200;
    private const double SingleReach = 3.0;
    private const double DoubleReach = 5.0;
    private const double CreativeReach = 5.0;
    private const double SurvivalReach = 4.5;
    private const double SurvivalEntityLoss = 0.5;
    private const float ExtraKnockback = 2.0f;

    public ExtendoGripItem()
    {
        SetMaxStackSize(1);
        SetMaxDamage(Durability);
    }

    internal static Item Grip { get; private set; }

    public int UsesPerTank => EquipmentSettings.GripActions.Value;

    internal static void Register()
    {
        Grip = CreateRegistry.AddItem("extendo_grip", new ExtendoGripItem());
        PlayerBlockBreakEvents.After.Register((world, player, pos, state, entity) => Wear(player));
        PlayerBlockPlaceEvents.After.Register((world, player, pos, state) => Wear(player));
        ServerLivingEntityEvents.AllowDamage.Register((entity, source, amount) =>
        {
            Wear(source.GetEntity() as Player);
            return true;
        });
    }

    public override Rarity GetRarity(ItemInstance itemInstance)
    {
        return itemInstance.IsEnchanted() ? Rarity.Rare : Rarity.Uncommon;
    }

    internal static bool IsGrip(ItemInstance stack) => stack.GetItem() is ExtendoGripItem;

    internal static bool IsHeldBy(Player player)
    {
        return IsGrip(player.GetMainHandItem()) || IsGrip(player.GetOffhandItem());
    }

    internal static double GetExtraReach(Player player)
    {
        bool inMain = IsGrip(player.GetMainHandItem());
        bool inOff = IsGrip(player.GetOffhandItem());
        if (inMain && inOff)
            return DoubleReach;
        return inMain || inOff ? SingleReach : 0.0;
    }

    internal static double GetBlockReach(Player player)
    {
        return (player.IsCreative() ? CreativeReach : SurvivalReach) + GetExtraReach(player);
    }

    internal static double GetEntityReach(Player player)
    {
        return player.IsCreative() ? GetBlockReach(player) : GetBlockReach(player) - SurvivalEntityLoss;
    }

    internal static double Extend(double squaredLimit, Player player)
    {
        double extra = GetExtraReach(player);
        double limit = System.Math.Sqrt(squaredLimit) + extra;
        return extra == 0.0 ? squaredLimit : limit * limit;
    }

    internal static float GetKnockback(DamageSource source, float strength)
    {
        return source.GetDirectEntity() is Player player && IsHeldBy(player) ? strength + ExtraKnockback : strength;
    }

    internal static bool LetsSneakUse(Player player)
    {
        return IsHeldBy(player) && Yields(player.GetMainHandItem()) && Yields(player.GetOffhandItem());
    }

    private static bool Yields(ItemInstance stack) => stack.IsEmpty() || IsGrip(stack);

    private static void Wear(Player player)
    {
        if (player == null || player.Level.IsClientSide)
            return;
        ItemInstance grip = IsGrip(player.GetMainHandItem()) ? player.GetMainHandItem() : player.GetOffhandItem();
        if (grip.GetItem() is ExtendoGripItem tool && !AirTank.TryPower(player, tool))
            grip.HurtAndBreak(1, player);
    }
}
