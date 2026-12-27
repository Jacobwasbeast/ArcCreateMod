using System.Collections.Generic;
using ArcCreate.Processing;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Fans.Treatments;

internal sealed class Haunting : AirTreatment
{
    private const int BlindTicks = 30;
    private const int SlowTicks = 20;
    private const float Spread = 0.3f;

    private readonly CatalystTag _catalysts = new("haunting", AirCatalyst.Haunting);

    internal Haunting() : base("haunting", new AirLook(0x000000, 0x126568, 1.0f, new AirSpark[]
    {
        new(ParticleType.ParticleSoulFireFlame, 1.0f / 128.0f, 0.125f),
        new(ParticleType.ParticleSmoke, 1.0f / 32.0f, 0.125f)
    }))
    {
    }

    internal override bool IsSource(Level level, BlockPos pos) => _catalysts.IsAt(level, pos);

    internal override bool Accepts(ItemInstance stack) => ProcessingRecipes.Haunting.Find(stack) != null;

    internal override void Treat(Level level, ItemInstance stack, List<ItemInstance> results)
    {
        ProcessingRecipes.Haunting.Find(stack)?.Apply(stack.GetCount(), level.Random, results);
    }

    internal override void Affect(Level level, Entity entity)
    {
        if (level.IsClientSide || entity is not LivingEntity living)
            return;
        living.AddEffect(new MobEffectInstance(MobEffects.Blindness, BlindTicks, 0, false, false), null);
        living.AddEffect(new MobEffectInstance(MobEffects.MovementSlowdown, SlowTicks, 1, false, false), null);
    }

    protected override void ShowParticles(Level level, double x, double y, double z)
    {
        AirParticles.Show(level, ParticleType.ParticleSoulFireFlame, x + AirParticles.Scatter(level, Spread), y + 0.45,
            z + AirParticles.Scatter(level, Spread));
        if (level.Random.NextInt(2) == 0)
            AirParticles.Show(level, ParticleType.ParticleSmoke, x, y + 0.25, z);
    }
}
