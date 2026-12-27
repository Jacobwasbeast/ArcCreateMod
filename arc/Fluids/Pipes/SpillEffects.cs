using Arc.Api.Transfer;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Fluids.Pipes;

internal static class SpillEffects
{
    private const int BurnSeconds = 3;

    internal static void Apply(Level level, AABB reach, FluidVariant fluid)
    {
        if (fluid.Fluid.Material == Material.Lava)
            Burn(level, reach);
        else if (fluid.Fluid.Material == Material.Water)
            Douse(level, reach);
    }

    private static void Burn(Level level, AABB reach)
    {
        foreach (Entity entity in level.GetEntities(null, reach, null))
            if (!entity.IsFireImmune())
                entity.SetSecondsOnFire(BurnSeconds);
    }

    private static void Douse(Level level, AABB reach)
    {
        foreach (Entity entity in level.GetEntities(null, reach, null))
            if (entity.IsOnFire())
                entity.ClearFire();
        for (int y = (int)System.Math.Floor(reach.MinY); y < reach.MaxY; y++)
        {
            var pos = new BlockPos((int)System.Math.Floor(reach.MinX), y, (int)System.Math.Floor(reach.MinZ));
            BlockState state = level.GetBlockState(pos);
            if (state.GetMaterial() == Material.Fire)
                level.SetBlock(pos, Blocks.Air.DefaultBlockState, Block.UpdateAll, false);
            else if (state.GetBlock() is CampfireBlock && state.GetValue(CampfireBlock.Lit))
                CampfireBlock.Extinguish(level, pos, state);
        }
    }
}
