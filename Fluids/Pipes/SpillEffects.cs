using System;
using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Fluids.Liquids;
using ArcCreate.Fluids.Potions;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Levels;

namespace ArcCreate.Fluids.Pipes;

internal static class SpillEffects
{
    private const int BurnSeconds = 3;
    private const int HasteTicks = 21;
    private const double InstantStrength = 0.5;

    private static readonly Dictionary<LiquidBlock, Action<Level, AABB, FluidVariant>> s_effects = new();

    internal static void Register()
    {
        s_effects.Add(Blocks.Water, Douse);
        s_effects.Add(Blocks.Lava, Burn);
        s_effects.Add(CreateFluids.Milk, Cure);
        s_effects.Add(CreateFluids.Tea, Hasten);
        s_effects.Add(PotionFluid.Block, Dose);
    }

    internal static void Apply(Level level, AABB reach, FluidVariant fluid)
    {
        if (s_effects.TryGetValue(fluid.Fluid, out Action<Level, AABB, FluidVariant> effect))
            effect(level, reach, fluid);
    }

    private static void Burn(Level level, AABB reach, FluidVariant fluid)
    {
        foreach (Entity entity in level.GetEntities(null, reach, null))
            if (!entity.IsFireImmune())
                entity.SetSecondsOnFire(BurnSeconds);
    }

    private static void Cure(Level level, AABB reach, FluidVariant fluid)
    {
        foreach (Entity entity in level.GetEntities(null, reach, null))
            if (entity is LivingEntity living && living.IsAffectedByPotions())
                living.RemoveAllEffects();
    }

    private static void Hasten(Level level, AABB reach, FluidVariant fluid)
    {
        foreach (Entity entity in level.GetEntities(null, reach, null))
            if (entity is LivingEntity living && living.IsAffectedByPotions())
                living.AddEffect(new MobEffectInstance(MobEffects.DigSpeed, HasteTicks, 0, false, false), null);
    }

    private static void Dose(Level level, AABB reach, FluidVariant fluid)
    {
        foreach (Entity entity in level.GetEntities(null, reach, null))
            if (entity is LivingEntity living && living.IsAffectedByPotions())
                foreach (MobEffectInstance effect in PotionFluid.GetEffects(fluid))
                    Dose(living, effect);
    }

    private static void Dose(LivingEntity living, MobEffectInstance dose)
    {
        if (!dose.Effect.IsInstantenous())
        {
            living.AddEffect(new MobEffectInstance(dose), null);
            return;
        }

        for (int i = 0; i < PipeNetwork.TransferInterval; i++)
            dose.Effect.ApplyInstantenousEffect(null, null, living, dose.Amplifier, InstantStrength);
    }

    private static void Douse(Level level, AABB reach, FluidVariant fluid)
    {
        foreach (Entity entity in level.GetEntities(null, reach, null))
            if (entity.IsOnFire())
                entity.ClearFire();
        for (int y = (int)Math.Floor(reach.MinY); y < reach.MaxY; y++)
        {
            var pos = new BlockPos((int)Math.Floor(reach.MinX), y, (int)Math.Floor(reach.MinZ));
            BlockState state = level.GetBlockState(pos);
            if (state.GetMaterial() == Material.Fire)
                level.SetBlock(pos, Blocks.Air.DefaultBlockState, Block.UpdateAll, false);
            else if (state.GetBlock() is CampfireBlock && state.GetValue(CampfireBlock.Lit))
                CampfireBlock.Extinguish(level, pos, state);
        }
    }
}
