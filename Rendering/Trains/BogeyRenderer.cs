using ArcCreate.Contraptions;
using ArcCreate.Trains.Bogeys;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Trains;

internal sealed class BogeyRenderer : BlockEntityRenderer
{
    private const float QuarterTurn = 90.0f;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        BlockState state = blockEntity.Level.GetBlockState(blockEntity.GetBlockPos());
        if (breakProgress >= 0 || blockEntity.Level is ContraptionLevel ||
            state.GetBlock() is not BogeyBlock bogey)
            return;
        BindTexture(Textures.BlocksLocation);
        BlockLight.Use(blockEntity.Level, blockEntity.GetBlockPos());
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x + 0.5f, (float)y + 0.5f, (float)z + 0.5f);
        if (BogeyBlock.AxisOf(state) == DirectionAxis.X)
            GlStateManager.Rotatef(QuarterTurn, 0.0f, 1.0f, 0.0f);
        BogeyPainter.Draw(bogey.IsLarge, ((BogeyBlockEntity)blockEntity).GetWheelAngle(bogey.IsLarge));
        GlStateManager.PopMatrix();
    }
}
