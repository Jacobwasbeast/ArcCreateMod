using System;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;

namespace ArcCreate.Equipment.Diving;

public sealed class DivingBootsItem : WornItem
{
    private const double JumpLift = 0.5;
    private const double Sinking = 0.05;
    private const double WalkBoost = 1.3;
    private const double SlowWalk = 0.145;
    private const double LavaBoost = 1.75;
    private const double LavaSprintBoost = 1.85;
    private const double LavaRiseBoost = 1.3;
    private const double LavaFallBoost = 2.5;
    private const double LavaFallDamping = 2.0;
    private const double LavaSurfaceJump = 0.5;

    public DivingBootsItem(ArmorMaterial material, Func<Item> repairedWith)
        : base(material, EquipmentSlot.Feet, repairedWith)
    {
    }

    internal static bool IsWornBy(LivingEntity wearer) => FindWorn(wearer) != null;

    internal static void Sink(LivingEntity wearer)
    {
        if (!IsWornBy(wearer) || !wearer.IsInWater() || wearer.IsSwimming() ||
            wearer is Player { Abilities.Flying: true })
            return;
        wearer.OnGround |= wearer.VerticalCollision;
        if (wearer.Jumping && wearer.OnGround)
        {
            wearer.Yd += JumpLift;
            wearer.OnGround = false;
        }
        else
        {
            wearer.Yd -= Sinking;
        }

        bool walks = wearer.Zza > 0.0f || wearer.Xxa != 0.0f;
        if (!walks || wearer.IsSneaking() || wearer.Xd * wearer.Xd + wearer.Zd * wearer.Zd >= SlowWalk * SlowWalk)
            return;
        wearer.Xd *= WalkBoost;
        wearer.Zd *= WalkBoost;
    }

    internal static void WadeThroughLava(LivingEntity wearer)
    {
        if (FindWorn(wearer) is not { IsFireResistant: true })
            return;
        double rise = wearer.Yd;
        double boost = LavaBoost;
        double lift = rise < 0.0 ? Math.Max(0.0, LavaFallBoost - Math.Abs(rise) * LavaFallDamping) : 1.0;
        if (wearer.OnGround)
        {
            LavaFooting.Set(wearer, true);
            if (wearer.IsSprinting())
                boost = LavaSprintBoost;
        }
        else
        {
            if (wearer.Jumping && LavaFooting.Has(wearer))
                lift = rise == 0.0 ? 0.0 : (DivingSuit.IsHeadInLava(wearer) ? 1.0 : LavaSurfaceJump) / rise;
            else if (rise > 0.0)
                lift = LavaRiseBoost;
            LavaFooting.Set(wearer, false);
        }

        wearer.Xd *= boost;
        wearer.Yd *= lift;
        wearer.Zd *= boost;
    }

    private static DivingBootsItem FindWorn(LivingEntity wearer)
    {
        return wearer.GetItemSlot(EquipmentSlot.Feet).GetItem() as DivingBootsItem;
    }
}
