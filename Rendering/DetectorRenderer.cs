using ArcCreate.Redstone.Detectors;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Rendering;

internal sealed class DetectorRenderer : BlockEntityRenderer
{
    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        ItemInstance item = ((DetectorBlockEntity)blockEntity).Filter.Item;
        BlockState state = blockEntity.Level.GetBlockState(blockEntity.Pos);
        if (breakProgress >= 0 || item.IsEmpty() || state.GetBlock() is not DetectorBlock block ||
            !FilterPainter.IsSeen(x, y, z))
            return;
        foreach (Direction side in Direction.Values)
        {
            if (block.FindSlot(state, side) is not { } slot)
                continue;
            BlockLight.Use(blockEntity.Level, blockEntity.Pos.Relative(side));
            FilterPainter.Draw(item, slot, (float)x, (float)y, (float)z);
        }

        BlockLight.Use(blockEntity.Level, blockEntity.Pos);
    }
}
