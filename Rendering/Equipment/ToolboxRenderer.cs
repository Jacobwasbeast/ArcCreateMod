using ArcCreate.Equipment.Toolboxes;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;

namespace ArcCreate.Rendering.Equipment;

internal sealed class ToolboxRenderer : BlockEntityRenderer
{
    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        BlockState state = blockEntity.Level.GetBlockState(blockEntity.Pos);
        if (breakProgress >= 0 || state.GetBlock() is not ToolboxBlock block)
            return;
        ToolboxLid lid = ((ToolboxBlockEntity)blockEntity).Lid;
        Minecraft.GetInstance().Textures.BindTexture(Textures.BlocksLocation);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x + 0.5f, (float)y + 0.5f, (float)z + 0.5f);
        GlStateManager.Rotatef(RotationClock.FullTurn / 2.0f - ToolboxBlock.FacingOf(state).ToYRot(), 0.0f, 1.0f,
            0.0f);
        ToolboxParts.DrawMoving(block.Color, lid.GetLid(a), lid.GetDrawers(a));
        GlStateManager.PopMatrix();
    }
}
