using ArcCreate.Logistics.Filters;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class FilterRenderer : BlockEntityRenderer
{
    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        if (breakProgress >= 0 || !FilterPainter.IsSeen(x, y, z))
            return;
        BlockLight.Use(blockEntity.Level, blockEntity.GetBlockPos().Relative(Direction.UP));
        FilterPainter.DrawSide((IFiltered)blockEntity, Direction.UP, (float)x, (float)y, (float)z);
        BlockLight.Use(blockEntity.Level, blockEntity.GetBlockPos());
    }
}
