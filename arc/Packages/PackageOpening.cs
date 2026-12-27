using System;
using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Packages;

internal static class PackageOpening
{
    private const float PopVolume = 0.75f;
    private const float RustleVolume = 0.25f;
    private const float RustlePitch = 1.15f;
    private const float SoundRange = 16.0f;
    private const int Scraps = 10;
    private const double ScrapSpeed = 0.125;
    private const double ScrapSpread = 0.5;

    internal static void Open(Level level, ItemInstance box, Vec3 at, Action<ItemInstance> give)
    {
        List<ItemInstance> contents = PackageContents.Read(box);
        foreach (ItemInstance stack in contents)
        {
            if (stack.GetItem() is SpawnEggItem)
                Hatch(level, stack, at);
            if (!stack.IsEmpty())
                give(stack);
        }
    }

    internal static void PlayPop(Level level, BlockPos pos)
    {
        level.PlaySound(null, pos, SoundEvents.BookPageTurn, SoundSource.Blocks, PopVolume, 1.0f, SoundRange);
        level.PlaySound(null, pos, SoundType.Cloth.BreakSound, SoundSource.Blocks, RustleVolume, RustlePitch,
            SoundRange);
    }

    internal static void Scatter(Level level, ItemInstance box, Vec3 at)
    {
        level.SendParticles(ParticleType.ParticleIconCrack, false, at.X, at.Y, at.Z, Scraps, ScrapSpread * 0.5,
            ScrapSpread * 0.5, ScrapSpread * 0.5, ScrapSpeed, new[] { Item.GetId(box.GetItem()), 0 });
    }

    private static void Hatch(Level level, ItemInstance egg, Vec3 at)
    {
        int error = 0;
        Entity hatched = SpawnEggItem.GetMob(level, SpawnEggItem.GetNamedIdFrom(egg), at.X, at.Y, at.Z, ref error, "");
        if (hatched == null)
            return;
        if (hatched is Mob mob && egg.HasCustomHoverName())
            mob.SetCustomName(egg.GetHoverName(), egg.GetOwnerUUID(), egg.WasCreatedByRestrictedPlayer());
        level.AddEntity(hatched);
        egg.Shrink(1);
    }
}
