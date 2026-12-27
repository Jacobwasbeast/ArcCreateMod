using System;
using ArcCreate.Packages;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Entities.Mobs.Animals.Water;
using ConsolesForever.Entities.Mobs.Monsters;

namespace ArcCreate.Decoration.Seats;

internal static class SeatHeights
{
    private const double SittingDrop = 0.25;

    private static readonly (Predicate<Entity> Matches, double Rise)[] s_rises =
    {
        (entity => entity is Parrot, 1.0 / 12.0), (entity => entity is Skeleton, 1.0 / 8.0),
        (entity => entity is Cat, 1.0 / 12.0), (entity => entity is Wolf, 1.0 / 16.0),
        (entity => entity is Spider, 1.0 / 8.0), (entity => entity is PackageEntity, 3.0 / 32.0),
        (entity => entity is TropicalFish, 1.0 / 16.0),
        (entity => entity is Pufferfish, 1.0 / 16.0), (entity => entity is Salmon, 1.0 / 24.0),
        (entity => entity is Fish, 1.0 / 8.0)
    };

    internal static double GetAttachment(Entity entity)
    {
        double drop = entity.GetRidingHeight();
        return drop < 0.0 ? SittingDrop - drop : 0.0;
    }

    internal static double Get(Entity entity)
    {
        foreach ((Predicate<Entity> matches, double rise) in s_rises)
            if (matches(entity))
                return rise;
        return 0.0;
    }
}
