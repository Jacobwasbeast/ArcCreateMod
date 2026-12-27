using System;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Equipment.Cannons.Hits;

internal sealed class PlantHit : IBlockHit
{
    private readonly Func<Block> _crop;

    internal PlantHit(Func<Block> crop)
    {
        _crop = crop;
    }

    public bool Strike(Level level, BlockPos pos, Direction side, double height)
    {
        if (level.IsClientSide || !level.HasChunkAt(pos))
            return true;
        BlockPos above = pos.Above();
        if (side != Direction.UP || !level.GetBlockState(above).GetMaterial().IsReplaceable())
            return false;
        Block crop = _crop();
        if (crop.CanSurvive(level, above, crop.DefaultBlockState))
            level.SetBlock(above, crop.DefaultBlockState, 3, false);
        return true;
    }
}
