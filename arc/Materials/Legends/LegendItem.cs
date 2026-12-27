using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Materials.Legends;

internal sealed class LegendItem : Item, IDroppedItem
{
    private const int BirthSparks = 20;
    private const int FewestGlints = 5;
    private const int MostGlints = 100;
    private const int SmallStack = 10;
    private const float GlintDivisor = 64.0f;
    private const double Drift = -0.1;

    private readonly bool _isFoil;

    internal LegendItem(bool isFoil)
    {
        _isFoil = isFoil;
    }

    public override bool IsFoil(ItemInstance itemInstance) => _isFoil;

    public override Rarity GetRarity(ItemInstance itemInstance) => Rarity.Uncommon;

    public void TickDropped(ItemEntity entity)
    {
        if (!entity.Level.IsClientSide)
        {
            entity.SetNoGravity(true);
            return;
        }

        Random random = entity.Level.Random;
        int glints = Math.Clamp(entity.GetItem().GetCount() - SmallStack, FewestGlints, MostGlints);
        if (random.NextFloat() < glints / GlintDivisor)
            entity.Level.AddParticle(ParticleType.ParticleEndRod, entity.X + random.NextFloat() - 0.5, entity.Y,
                entity.Z + random.NextFloat() - 0.5, 0.0, Drift, 0.0, Array.Empty<int>());
    }

    internal static void ShowBirth(Level level, ItemEntity entity)
    {
        entity.SetNoGravity(true);
        level.SendParticles(ParticleType.ParticleWitchMagic, false, entity.X, entity.Y, entity.Z, BirthSparks, 0.0,
            0.5, 0.0, 1.0, Array.Empty<int>());
        level.SendParticles(ParticleType.ParticleEndRod, false, entity.X, entity.Y, entity.Z, BirthSparks, 0.0, 0.5,
            0.0, 0.5, Array.Empty<int>());
    }
}
