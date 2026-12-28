using ArcCreate.Contraptions.Stickers;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Contraptions;

internal sealed class StickerRenderer : BlockEntityRenderer
{
    private const float Travel = 0.25f;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        BlockState state = blockEntity.Level.GetBlockState(blockEntity.GetBlockPos());
        if (breakProgress >= 0 || state.GetBlock() is not StickerBlock)
            return;
        Direction facing = StickerBlock.FacingOf(state);
        float reach = ((StickerBlockEntity)blockEntity).GetReach(state, a);
        float moved = reach * reach * Travel;
        BindTexture(Textures.BlocksLocation);
        SpinningParts.StickerHead.Draw((float)x + facing.StepX * moved, (float)y + facing.StepY * moved,
            (float)z + facing.StepZ * moved, facing, facing.Axis, 0.0f);
    }
}
