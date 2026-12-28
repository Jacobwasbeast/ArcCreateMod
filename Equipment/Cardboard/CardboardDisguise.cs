using ArcCreate.Advancements;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Equipment.Cardboard;

internal static class CardboardDisguise
{
    internal const float Width = 0.6f;
    internal const float Height = 0.8f;
    internal const float EyeHeight = 0.6f;
    private const float CrawlingHeight = 0.6f;
    private const double SightRange = 2.0;
    private const int ForgetTicks = 16;

    internal static bool IsHiding(Entity entity)
    {
        if (entity is not LivingEntity wearer || !wearer.IsSneaking())
            return false;
        if (wearer is Player player && (player.Abilities.Flying || player.IsFallFlying() || player.IsSwimming() ||
                                        player.IsSleeping() || player.IsCrawling()))
            return false;
        return IsWorn(wearer, EquipmentSlot.Head) && IsWorn(wearer, EquipmentSlot.Chest) &&
               IsWorn(wearer, EquipmentSlot.Legs) && IsWorn(wearer, EquipmentSlot.Feet);
    }

    internal static bool IsBoxSized(Entity entity) => entity.BbHeight == Height;

    internal static bool IsOutOfSight(Entity target, Entity looker)
    {
        return IsHiding(target) && looker.DistanceToSqr(target) > SightRange * SightRange;
    }

    internal static bool Resize(Player player)
    {
        if (IsHiding(player))
        {
            if (IsBoxSized(player))
                return true;
            player.SetSize(Width, Height);
            LogisticsAdvancements.CardboardArmor.AwardTo(player);
            return true;
        }

        if (IsBoxSized(player))
            player.SetSize(Width, CrawlingHeight);
        return false;
    }

    internal static void Forget(Mob mob)
    {
        if (mob.TickCount % ForgetTicks != 0 || mob.Level.IsClientSide)
            return;
        if (IsHiding(mob.GetTarget()))
        {
            mob.SetTarget(null);
            foreach (InternalGoal goal in mob.TargetSelector.AvailableGoals)
                if (goal.IsRunning && goal.Goal is TargetGoal or MobNearestPlayerTargetGoal)
                    goal.Goal.Stop();
        }

        if (mob is INeutralMob neutral && neutral.GetPersistentAngerTarget() is { Length: > 0 } angerTarget &&
            IsHiding(mob.Level.GetPlayerByUUID(angerTarget)))
        {
            mob.SetLastHurtByMob(null);
            neutral.SetPersistentAngerTarget("");
            mob.SetTarget(null);
            neutral.SetRemainingPersistentAngerTime(0);
        }

        if (!IsHiding(mob.GetLastHurtByMob()))
            return;
        mob.SetLastHurtByMob(null);
        mob.LastHurtByPlayer = null;
    }

    private static bool IsWorn(LivingEntity wearer, EquipmentSlot slot)
    {
        return wearer.GetItemSlot(slot).GetItem() is CardboardArmorItem;
    }
}
