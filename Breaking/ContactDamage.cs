using System;
using ArcCreate.Kinetics;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Breaking;

internal static class ContactDamage
{
    private const double Inset = 0.1;
    private const float Slow = 16.0f;
    private const float Medium = 32.0f;
    private const float Fast = 64.0f;
    private const float MostSlow = 2.0f;
    private const float MostFaster = 4.0f;
    private const float Least = 1.0f;
    private const float Most = 10.0f;

    internal static float FromSpeed(float speed)
    {
        speed = Math.Abs(speed);
        return Math.Clamp(Math.Min(speed / Slow, MostSlow) + Math.Min(speed / Medium, MostFaster) +
                          Math.Min(speed / Fast, MostFaster), Least, Most);
    }

    internal static void Hurt(Level level, BlockPos pos, Entity entity, MachineDamage source)
    {
        if (entity is ItemEntity || !IsInside(pos, entity) ||
            level.GetBlockEntity(pos) is not KineticBlockEntity machine || machine.Speed == 0.0f)
            return;
        entity.Hurt(source, FromSpeed(machine.Speed));
    }

    private static bool IsInside(BlockPos pos, Entity entity)
    {
        return AABB.NewTemp(pos.X + Inset, pos.Y + Inset, pos.Z + Inset, pos.X + 1.0 - Inset, pos.Y + 1.0 - Inset,
            pos.Z + 1.0 - Inset).Intersects(entity.BoundingBox);
    }
}
