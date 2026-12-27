using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;

namespace ArcCreate.Stock.Networks;

internal readonly record struct LinkPlace(int Dimension, BlockPos Pos)
{
    internal static LinkPlace Of(BlockEntity entity)
    {
        return new LinkPlace(entity.Level.Dimension.GetDimensionType().Id, entity.Pos);
    }
}
