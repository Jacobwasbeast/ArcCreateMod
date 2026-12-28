using ArcCreate.Packages.Ports;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Packages;

internal sealed class PostboxRenderer : BlockEntityRenderer
{
    private const float QuarterTurn = 90.0f;
    private const float HalfTurn = 180.0f;
    private const float PivotY = 2.0f / 16.0f;
    private const float PivotZ = -6.0f / 16.0f;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        BlockState state = blockEntity.Level.GetBlockState(blockEntity.Pos);
        if (breakProgress >= 0 || state.GetBlock() is not PostboxBlock)
            return;
        BindTexture(Textures.BlocksLocation);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x + 0.5f, (float)y + 0.5f, (float)z + 0.5f);
        GlStateManager.Rotatef(HalfTurn - PostboxBlock.FacingOf(state).ToYRot(), 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(0.0f, PivotY, PivotZ);
        GlStateManager.Rotatef(-((PostboxBlockEntity)blockEntity).Flag.GetTurn(a) * QuarterTurn, 1.0f, 0.0f, 0.0f);
        GlStateManager.Translatef(0.0f, -PivotY, -PivotZ);
        PortParts.Flag.DrawHere(Direction.North);
        GlStateManager.PopMatrix();
        base.Render(blockEntity, x, y, z, a, breakProgress, translucent, alpha, useDisplayList);
    }
}
