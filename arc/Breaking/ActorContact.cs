using System;
using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Breaking;

internal static class ActorContact
{
    private const double DamagePerSpeed = 6.0;
    private const double SpeedPower = 0.4;
    private const double Least = 2.0;
    private const double Most = 10.0;
    private const double Lift = 0.25;
    private const double Strongest = 4.0;

    internal static void Touch(ActorContext context, BlockPos pos, MachineDamage damage, bool throws)
    {
        if (damage == null && !throws)
            return;
        if (context.Contraption.Entity is OrientedContraptionEntity { IsSparing: true })
            return;
        bool isClient = context.Level.IsClientSide;
        foreach (Entity entity in context.Level.GetEntitiesOfClass(typeof(Entity),
                     AABB.NewTemp(pos.X, pos.Y, pos.Z, pos.X + 1.0, pos.Y + 1.0, pos.Z + 1.0)))
        {
            if (entity is ItemEntity or ContraptionEntity ||
                entity.IsPassengerOfSameVehicle(context.Contraption.Entity))
                continue;
            if (damage != null && !isClient)
                entity.Hurt(damage, (float)Math.Clamp(
                    DamagePerSpeed * Math.Pow(context.LocalMotion.Length, SpeedPower) + 1.0, Least, Most));
            if (throws && isClient == entity is Player)
            {
                Throw(entity, context.Motion);
                context.Behaviour.OnThrown(entity);
            }
        }
    }

    private static void Throw(Entity entity, Vector3d motion)
    {
        Vector3d boost = motion + new Vector3d(0.0, motion.Length * Lift, 0.0);
        double strength = boost.Length;
        if (strength > Strongest)
            boost *= Strongest / strength;
        entity.Xd += boost.X;
        entity.Yd += boost.Y;
        entity.Zd += boost.Z;
        entity.HurtMarked = true;
    }
}
