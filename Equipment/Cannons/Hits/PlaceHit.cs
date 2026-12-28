using System;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Equipment.Cannons.Hits;

internal sealed class PlaceHit : IBlockHit
{
    private const double HalfBlock = 0.5;

    private readonly Func<Block> _block;

    internal PlaceHit(Func<Block> block)
    {
        _block = block;
    }

    public bool Strike(Level level, BlockPos pos, Direction side, double height)
    {
        if (level.IsClientSide || !level.HasChunkAt(pos))
            return true;
        BlockPos beside = pos.Relative(side);
        if (!level.GetBlockState(beside).GetMaterial().IsReplaceable())
            return false;
        if (side == Direction.UP)
        {
            level.SetBlock(beside, _block().DefaultBlockState, 3, false);
            return true;
        }

        double y = height - HalfBlock;
        if (!level.IsEmptyBlock(beside.Above()))
            y = Math.Min(y, beside.Y);
        if (!level.IsEmptyBlock(beside.Below()))
            y = Math.Max(y, beside.Y);
        level.AddEntity(new FallingBlockEntity(level, beside.X + HalfBlock, y, beside.Z + HalfBlock,
            _block().DefaultBlockState) { Time = 1 });
        return true;
    }
}
