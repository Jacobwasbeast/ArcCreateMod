using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Drills;

internal static class StoneGenerator
{
    internal static BlockState FindProduct(Level level, BlockPos pos)
    {
        bool onSoulSoil = level.GetBlockState(pos.Below()).GetBlock() == Blocks.SoulSoil;
        foreach (Direction source in Direction.Values)
        {
            if (!IsLiquid(level, pos.Relative(source), Material.Lava))
                continue;
            foreach (Direction side in DirectionPlane.Horizontal.Iterator())
            {
                if (side == source)
                    continue;
                BlockPos beside = pos.Relative(side);
                if (IsLiquid(level, beside, Material.Water))
                    return Blocks.Cobblestone.DefaultBlockState;
                if (onSoulSoil && level.GetBlockState(beside).GetBlock() == Blocks.BlueIce)
                    return Blocks.Basalt.DefaultBlockState;
            }
        }

        return null;
    }

    private static bool IsLiquid(Level level, BlockPos pos, Material material)
    {
        return level.HasChunkAt(pos) && level.GetLiquidBlock(pos).Material == material;
    }
}
