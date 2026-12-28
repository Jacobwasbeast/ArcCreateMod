using System.Collections.Generic;
using ArcCreate.Processing;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs.Golems;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Fans.Treatments;

internal sealed class Washing : AirTreatment
{
    private const float Damage = 2.0f;
    private const float HissVolume = 0.7f;
    private const float HissPitch = 1.6f;
    private const float HissRange = 0.4f;
    private const float SoundRange = 16.0f;
    private const float Spread = 0.5f;
    private const float DropRed = 0.001f;
    private const float DropGreen = 1.0f / 3.0f;

    internal Washing() : base("splashing", new AirLook(0x4499FF, 0x2277FF, 1.0f, new AirSpark[]
    {
        new(ParticleType.ParticleBubble, 1.0f / 32.0f, 0.125f),
        new(ParticleType.ParticleBubblePop, 1.0f / 32.0f, 0.125f)
    }))
    {
    }

    internal override bool IsSource(Level level, BlockPos pos) => level.IsWaterAt(pos);

    internal override bool Accepts(ItemInstance stack) => ProcessingRecipes.Splashing.Find(stack) != null;

    internal override void Treat(Level level, ItemInstance stack, List<ItemInstance> results)
    {
        ProcessingRecipes.Splashing.Find(stack)?.Apply(stack.GetCount(), level.Random, results);
    }

    internal override void Affect(Level level, Entity entity)
    {
        if (level.IsClientSide)
            return;
        if (entity is EnderMan or SnowMan or Blaze)
            entity.Hurt(DamageSource.Drown, Damage);
        if (!entity.IsOnFire())
            return;
        entity.ClearFire();
        level.PlaySound(null, new BlockPos(entity), SoundEvents.FireExtinguish, SoundSource.Neutral, HissVolume,
            HissPitch + (level.Random.NextFloat() - level.Random.NextFloat()) * HissRange, SoundRange);
    }

    protected override void ShowParticles(Level level, double x, double y, double z)
    {
        AirParticles.Show(level, ParticleType.ParticleRedDust, x + AirParticles.Scatter(level, Spread), y + 0.5,
            z + AirParticles.Scatter(level, Spread), DropRed, DropGreen, 1.0);
        AirParticles.Show(level, ParticleType.ParticleSpit, x + AirParticles.Scatter(level, Spread), y + 0.5,
            z + AirParticles.Scatter(level, Spread), 0.0, 0.125);
    }
}
