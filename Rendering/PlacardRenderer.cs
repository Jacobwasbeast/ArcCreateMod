using ArcCreate.Decoration.Displays;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;

namespace ArcCreate.Rendering;

internal sealed class PlacardRenderer : BlockEntityRenderer
{
    private const float Depth = 4.5f / 16.0f;
    private const float SolidScale = 0.5f;
    private const float FlatScale = 0.375f;
    private const float RightAngle = 90.0f;
    private const float HalfTurn = 180.0f;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var placard = (PlacardBlockEntity)blockEntity;
        BlockState state = placard.Level.GetBlockState(placard.Pos);
        if (breakProgress >= 0 || placard.Item.IsEmpty() || state.GetBlock() is not PlacardBlock)
            return;
        AttachFace face = PlacardBlock.FaceOf(state);
        bool isCeiling = face == GrindstoneBlock.Ceiling;
        float scale = BeltItemPainter.IsSolid(placard.Item) ? SolidScale : FlatScale;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x + 0.5f, (float)y + 0.5f, (float)z + 0.5f);
        GlStateManager.Rotatef((isCeiling ? 0.0f : HalfTurn) - PlacardBlock.FacingOf(state).ToYRot(), 0.0f, 1.0f,
            0.0f);
        if (face != GrindstoneBlock.Wall)
            GlStateManager.Rotatef(isCeiling ? -RightAngle : RightAngle, 1.0f, 0.0f, 0.0f);
        GlStateManager.Translatef(0.0f, 0.0f, Depth);
        GlStateManager.Scalef(scale, scale, scale);
        Minecraft.GetInstance().ItemRenderer.RenderStatic(placard.Item, null, TransformType.Fixed, 1.0f, false, null);
        GlStateManager.PopMatrix();
    }
}
