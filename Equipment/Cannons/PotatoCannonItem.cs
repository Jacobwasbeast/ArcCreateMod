using System;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Equipment.Backtanks;
using ArcCreate.Equipment.Gadgets;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;

namespace ArcCreate.Equipment.Cannons;

public sealed class PotatoCannonItem : AirTool, ISteadyTool
{
    private const int Durability = 100;
    private const int EnchantmentValue = 1;
    private const double Speed = 2.0;
    private const double SpraySpread = 0.1;
    private const double SteepLook = 0.999;
    private const float SprayJitter = 40.0f;
    private const float FullTurn = 360.0f;
    private const float PitchSpread = 0.25f;
    private const float DamagePerPower = 0.2f;
    private const float KnockbackPerPunch = 0.5f;
    private const float RecoveryPerLevel = 0.125f;
    private const int BurnSeconds = 100;

    private static readonly Vector3d s_barrel = new(0.75, -0.15, 1.5);
    private static readonly Vector3d s_correction = new(-0.05, 0.0, 0.0);

    public PotatoCannonItem()
    {
        SetMaxStackSize(1);
        SetMaxDamage(Durability);
    }

    internal override int UsesPerTank => EquipmentSettings.CannonShots.Value;

    internal static ItemInstance FindAmmo(Player player)
    {
        if (ProjectileTypes.Find(player.GetOffhandItem()) != null)
            return player.GetOffhandItem();
        if (ProjectileTypes.Find(player.GetMainHandItem()) != null)
            return player.GetMainHandItem();
        for (uint slot = 0; slot < player.Inventory.GetContainerSize(); slot++)
        {
            ItemInstance stack = player.Inventory.GetItem(slot);
            if (ProjectileTypes.Find(stack) != null)
                return stack;
        }

        return ItemInstance.Empty;
    }

    internal static float GetDamageFactor(ItemInstance cannon)
    {
        return 1.0f + EnchantmentHelper.GetItemEnchantmentLevel(Enchantments.PowerArrows, cannon) * DamagePerPower;
    }

    internal static float GetExtraKnockback(ItemInstance cannon)
    {
        return EnchantmentHelper.GetItemEnchantmentLevel(Enchantments.PunchArrows, cannon) * KnockbackPerPunch;
    }

    public override int GetEnchantmentValue() => EnchantmentValue;

    public override bool CanAttackBlock(BlockState state, Level level, BlockPos pos, Player player) => false;

    public override bool TestUse(Level level, Player player, InteractionHand hand) => !FindAmmo(player).IsEmpty();

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData)
    {
        return FindAmmo(tooltipData.Player).IsEmpty() ? null : StringId.TooltipsFire;
    }

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance cannon = player.GetItemInHand(hand);
        if (GadgetUse.ShouldYield(player, cannon, hand))
            return new InteractionResultHolder(InteractionResult.Fail, cannon);
        ItemInstance ammo = FindAmmo(player);
        if (ProjectileTypes.Find(ammo) is not { } type)
            return new InteractionResultHolder(InteractionResult.Pass, cannon);
        if (level.IsClientSide)
        {
            GadgetUse.Fired?.Invoke(player, hand);
            return new InteractionResultHolder(InteractionResult.Success, cannon);
        }

        Shoot(level, player, hand, cannon, ammo, type);
        return new InteractionResultHolder(InteractionResult.Success, cannon);
    }

    private void Shoot(Level level, Player player, InteractionHand hand, ItemInstance cannon, ItemInstance ammo,
        ProjectileType type)
    {
        Vector3d barrel = GadgetUse.GetBarrel(player, hand, s_barrel);
        Vector3d correction = GadgetUse.GetBarrel(player, hand, s_correction) - GadgetUse.GetEye(player);
        Vector3d look = GadgetUse.GetLook(player);
        Vector3d motion = (look + correction).Normalize() * (Speed * type.Velocity);
        float pitch = type.SoundPitch + (level.Random.NextFloat() - 0.5f) * PitchSpread;
        ItemInstance shot = ammo.Copy();
        int recovery = EnchantmentHelper.GetItemEnchantmentLevel(CreateCannons.Recovery, cannon);
        float turn = FullTurn * level.Random.NextFloat();
        for (int i = 0; i < type.Split; i++)
        {
            var projectile = new PotatoProjectileEntity(level, player, shot);
            projectile.Strengthen(GetDamageFactor(cannon), GetExtraKnockback(cannon));
            if (recovery > 0 && i == 0)
                projectile.RecoveryChance = RecoveryPerLevel + recovery * RecoveryPerLevel;
            if (EnchantmentHelper.GetItemEnchantmentLevel(Enchantments.FlamingArrows, cannon) > 0)
                projectile.SetSecondsOnFire(BurnSeconds);
            projectile.Launch(barrel, type.Split == 1 ? motion : motion + Spray(level, motion, turn, i, type.Split));
            level.AddEntity(projectile);
        }

        CannonEffects.PlayShot(player, barrel, look, shot, pitch);
        GadgetUse.Kick(player, hand);
        Spend(player, ammo);
        if (!AirTank.TryPower(player, this))
            cannon.HurtAndBreak(1, player);
        GadgetUse.Cool(player, cannon, hand, type.ReloadTicks);
    }

    private static void Spend(Player player, ItemInstance ammo)
    {
        if (player.IsCreative())
            return;
        ammo.Shrink(1);
        if (ammo.IsEmpty())
            player.Inventory.RemoveItem(ammo);
    }

    private static Vector3d Spray(Level level, Vector3d motion, float turn, int index, int count)
    {
        float jitter = SprayJitter * (level.Random.NextFloat() - 0.5f);
        Vector3d offset = new Vector3d(0.0, SpraySpread, 0.0).Rotate(turn + index * FullTurn / count + jitter,
            DirectionAxis.Z);
        Vector3d forward = motion.Normalize();
        Vector3d up = Math.Abs(forward.Y) > SteepLook
            ? new Vector3d(0.0, 0.0, Math.Sign(forward.Y))
            : new Vector3d(0.0, 1.0, 0.0);
        Vector3d right = forward.Cross(up).Normalize();
        up = right.Cross(forward).Normalize();
        return right * offset.X + up * offset.Y + forward * offset.Z;
    }
}
