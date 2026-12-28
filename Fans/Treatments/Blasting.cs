using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Levels;

namespace ArcCreate.Fans.Treatments;

internal sealed class Blasting : AirTreatment
{
    private const int BurnSeconds = 10;
    private const float Damage = 4.0f;

    private readonly CatalystTag _catalysts = new("blasting", AirCatalyst.Blasting);

    internal Blasting() : base("blasting", new AirLook(0xFF4400, 0xFF8855, 0.5f, new AirSpark[]
    {
        new(ParticleType.ParticleFlame, 1.0f / 32.0f, 0.25f),
        new(ParticleType.ParticleLava, 1.0f / 16.0f, 0.25f)
    }))
    {
    }

    internal override bool IsSource(Level level, BlockPos pos)
    {
        return level.GetBlockState(pos).GetMaterial() == Material.Lava || _catalysts.IsAt(level, pos);
    }

    internal override bool Accepts(ItemInstance stack)
    {
        return !FindResult(stack).IsEmpty() || !stack.GetItem().IsFireResistant;
    }

    internal override void Treat(Level level, ItemInstance stack, List<ItemInstance> results)
    {
        ItemInstance result = FindResult(stack);
        ItemInstance smoked = Cooking.Find(FurnaceRecipesType.Smoking, stack);
        if (!result.IsEmpty() && (smoked.IsEmpty() || smoked.GetItem() != result.GetItem()))
            Cooking.Cook(result, stack.GetCount(), results);
    }

    internal override void Affect(Level level, Entity entity)
    {
        if (level.IsClientSide || entity.IsFireImmune())
            return;
        entity.SetSecondsOnFire(BurnSeconds);
        entity.Hurt(DamageSource.Lava, Damage);
    }

    protected override void ShowParticles(Level level, double x, double y, double z)
    {
        AirParticles.Show(level, ParticleType.ParticleLargeSmoke, x, y + 0.25, z, 0.0, 0.0625);
    }

    private static ItemInstance FindResult(ItemInstance stack)
    {
        ItemInstance smelted = Cooking.Find(FurnaceRecipesType.Smelting, stack);
        return smelted.IsEmpty() ? Cooking.Find(FurnaceRecipesType.Blasting, stack) : smelted;
    }
}
