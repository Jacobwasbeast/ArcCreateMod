using ArcCreate.Logistics.Chutes;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class ChuteRenderer : BlockEntityRenderer
{
    private const float Middle = 0.5f;
    private const float ItemScale = 0.5f;
    private const float Turn = 180.0f;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var chute = (ChuteBlockEntity)blockEntity;
        if (breakProgress >= 0 || chute.Item.IsEmpty())
            return;
        BlockState state = chute.State;
        if (state.GetBlock() is not BaseChuteBlock block || block.FacingOf(state) != Direction.Down)
            return;
        float position = chute.LastPosition + (chute.Position - chute.LastPosition) * a;
        if (!block.HasWindow(state) && (chute.Air.Reach == 0.0f || position > Middle))
            return;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x + Middle, (float)y + position, (float)z + Middle);
        GlStateManager.Scalef(ItemScale, ItemScale, ItemScale);
        GlStateManager.Rotatef(position * Turn, 1.0f, 0.0f, 0.0f);
        GlStateManager.Rotatef(position * Turn, 0.0f, 1.0f, 0.0f);
        Minecraft.GetInstance().ItemRenderer.RenderStatic(chute.Item, null, TransformType.Fixed, 1.0f, false, null);
        GlStateManager.PopMatrix();
    }
}
