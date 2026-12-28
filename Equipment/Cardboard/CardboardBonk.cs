using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Levels;
using ConsolesForever.Network.Packets.Clientbound.Entities;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcCreate.Equipment.Cardboard;

internal static class CardboardBonk
{
    private const float HitVolume = 0.75f;
    private const float BlockVolume = 0.5f;
    private const float Pitch = 1.85f;
    private const float BasePush = 2.0f;
    private const float SprintCharge = 0.9f;
    private const float PushShare = 0.5f;
    private const float Degree = MathF.PI / 180.0f;
    private const double AttackerSlowdown = 0.6;
    private const int StunTicks = 60;
    private const int StunLevel = 9;

    internal static InteractionResult HitBlock(Player player, Level level, InteractionHand hand, BlockPos pos,
        Direction direction)
    {
        if (player.GetItemInHand(hand).GetItem() == CreateCardboardGear.Sword)
            level.PlaySound(player, pos, CreateCardboardGear.BonkSound, SoundSource.Players, BlockVolume, Pitch,
                EquipmentSounds.Range);
        return InteractionResult.Pass;
    }

    internal static InteractionResult HitEntity(Player player, Level level, InteractionHand hand, Entity entity,
        HitResult hitResult)
    {
        if (entity is not LivingEntity target || target.GetMobType() == MobType.Arthropod ||
            player.GetMainHandItem().GetItem() != CreateCardboardGear.Sword)
            return InteractionResult.Pass;
        if (!level.IsClientSide)
            level.PlaySound(null, new BlockPos(player), CreateCardboardGear.BonkSound, SoundSource.Players, HitVolume,
                Pitch, EquipmentSounds.Range);
        float push = BasePush + EnchantmentHelper.GetKnockbackBonus(player, target);
        if (player.IsSprinting() && player.GetAttackStrengthScale(PushShare) > SprintCharge)
            push++;
        Push(target, player, push * PushShare);
        if (IsStunned(target))
            target.AddEffect(new MobEffectInstance(MobEffects.MovementSlowdown, StunTicks, StunLevel, true, false),
                player);
        player.Xd *= AttackerSlowdown;
        player.Zd *= AttackerSlowdown;
        player.SetSprinting(false);
        return InteractionResult.Success;
    }

    private static void Push(LivingEntity target, Player attacker, float strength)
    {
        target.StopRiding();
        double xd = target.Xd;
        double yd = target.Yd;
        double zd = target.Zd;
        target.Knockback(attacker, strength, Mth.Sin(attacker.YRot * Degree), -Mth.Cos(attacker.YRot * Degree));
        if (target.Level.IsClientSide || target is not Player pushed)
            return;
        pushed.SendPacket(new ClientboundSetEntityMotionPacket(pushed));
        (target.Xd, target.Yd, target.Zd) = (xd, yd, zd);
    }

    private static bool IsStunned(LivingEntity target)
    {
        ulong type = target.GetType();
        return target is not Player && !EntityType.ETYPEDerivedFrom(EntityType.Enemy, type) &&
               !EntityType.ETYPEDerivedFrom(EntityType.WaterAnimal, type) &&
               !EntityType.ETYPEDerivedFrom(EntityType.AmbientCreature, type);
    }
}
