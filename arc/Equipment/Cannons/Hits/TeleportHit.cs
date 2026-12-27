using System;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Equipment.Cannons.Hits;

internal sealed class TeleportHit : IEntityHit
{
    private const int Attempts = 16;

    private readonly int _diameter;

    internal TeleportHit(int diameter)
    {
        _diameter = diameter;
    }

    public bool Strike(ItemInstance ammo, Entity target)
    {
        Level level = target.Level;
        if (level.IsClientSide)
            return true;
        if (target is not LivingEntity living)
            return false;
        (double fromX, double fromY, double fromZ) = (living.X, living.Y, living.Z);
        for (int i = 0; i < Attempts; i++)
        {
            double x = fromX + (level.Random.NextDouble() - 0.5) * _diameter;
            double y = Math.Clamp(fromY + level.Random.NextInt(_diameter) - _diameter / 2, 0.0,
                level.GetHeight() - 1.0);
            double z = fromZ + (level.Random.NextDouble() - 0.5) * _diameter;
            if (living.IsPassenger())
                living.StopRidingBeforeTeleport();
            if (!living.RandomTeleport(x, y, z))
                continue;
            SoundEvent sound = living.GetType() == EntityType.Fox
                ? SoundEvents.FoxTeleport
                : SoundEvents.ChorusFruitTeleport;
            level.PlaySound(null, fromX, fromY, fromZ, sound, SoundSource.Players, 1.0f, 1.0f, EquipmentSounds.Range);
            living.PlaySound(sound, 1.0f, 1.0f);
            living.Xd = living.Yd = living.Zd = 0.0;
            return true;
        }

        return false;
    }
}
