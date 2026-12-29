using Arc.Api.Entity.Event;
using Arc.Api.Event.Player;
using ArcCreate.Equipment.Backtanks;
using ArcCreate.Settings.Server;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcCreate.Equipment.Grips;

public sealed class ExtendoGripItem : AirTool
{
    private const int Durability = 200;
    private const float ExtraKnockback = 2.0f;

    public ExtendoGripItem()
    {
        SetMaxStackSize(1);
        SetMaxDamage(Durability);
    }

    internal static Item Grip { get; private set; }

    internal override int UsesPerTank => EquipmentSettings.GripActions.Value;

    internal static void Register()
    {
        Grip = CreateRegistry.AddItem("extendo_grip", new ExtendoGripItem());
        GripReach.Register();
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

    public override bool UsesBlocksWhileSneaking(ItemInstance item, Player player) => true;

    internal static bool IsGrip(ItemInstance stack) => stack.GetItem() is ExtendoGripItem;

    internal static bool IsHeldBy(Player player)
    {
        return IsGrip(player.GetMainHandItem()) || IsGrip(player.GetOffhandItem());
    }

    internal static float GetKnockback(DamageSource source, float strength)
    {
        return source.GetDirectEntity() is Player player && IsHeldBy(player) ? strength + ExtraKnockback : strength;
    }

    private static void Wear(Player player)
    {
        if (player == null || player.Level.IsClientSide)
            return;
        ItemInstance grip = IsGrip(player.GetMainHandItem()) ? player.GetMainHandItem() : player.GetOffhandItem();
        if (grip.GetItem() is ExtendoGripItem tool && !AirTank.TryPower(player, tool))
            grip.HurtAndBreak(1, player);
    }
}
