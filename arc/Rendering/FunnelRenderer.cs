using ArcCreate.Logistics.Funnels;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class FunnelRenderer : BlockEntityRenderer
{
    private const float Pivot = 9.5f / 16.0f;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        BlockState state = blockEntity.Level.GetBlockState(blockEntity.Pos);
        if (breakProgress >= 0 || state.GetBlock() is not BaseFunnelBlock block)
            return;
        var funnel = (FunnelBlockEntity)blockEntity;
        if (!funnel.Filter.Item.IsEmpty() && FilterPainter.IsSeen(x, y, z))
            foreach (Direction side in Direction.Values)
                if (FunnelFilterSlots.Find(state, side) is { } slot)
                    FilterPainter.Draw(funnel.Filter.Item, slot, (float)x, (float)y, (float)z);
        Direction facing = block.FacingOf(state);
        if (facing.Axis == DirectionAxis.Y)
            return;
        BindTexture(Textures.BlocksLocation);
        Flaps.Draw(block is FunnelBlock ? SpinningParts.FunnelFlap : SpinningParts.BeltFunnelFlap, (float)x, (float)y,
            (float)z, facing, funnel.GetFlap(a), block.GetFlapOffset(state), Pivot);
    }
}
