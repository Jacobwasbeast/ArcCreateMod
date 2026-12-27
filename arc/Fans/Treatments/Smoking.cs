using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Levels;

namespace ArcCreate.Fans.Treatments;

internal sealed class Smoking : AirTreatment
{
    private const int BurnSeconds = 2;
    private const float Damage = 2.0f;

    private readonly CatalystTag _catalysts = new("smoking", AirCatalyst.Smoking);

    internal Smoking() : base("smoking", new AirLook(0x000000, 0x555555, 1.0f, new AirSpark[]
    {
        new(ParticleType.ParticleSmoke, 1.0f / 32.0f, 0.125f),
        new(ParticleType.ParticleLargeSmoke, 1.0f / 32.0f, 0.125f)
    }))
    {
    }

    internal override bool IsSource(Level level, BlockPos pos) => _catalysts.IsAt(level, pos);

    internal override bool Accepts(ItemInstance stack)
    {
        return !Cooking.Find(FurnaceRecipesType.Smoking, stack).IsEmpty();
    }

    internal override void Treat(Level level, ItemInstance stack, List<ItemInstance> results)
    {
        Cooking.Cook(Cooking.Find(FurnaceRecipesType.Smoking, stack), stack.GetCount(), results);
    }

    internal override void Affect(Level level, Entity entity)
    {
        if (level.IsClientSide || entity.IsFireImmune())
            return;
        entity.SetSecondsOnFire(BurnSeconds);
        entity.Hurt(DamageSource.InFire, Damage);
    }

    protected override void ShowParticles(Level level, double x, double y, double z)
    {
        AirParticles.Show(level, ParticleType.ParticleExplode, x, y + 0.25, z, 0.0, 0.0625);
    }
}
