using Arc.Api.Client.Models;
using ArcCreate.Redstone.Levers;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class AnalogLeverRenderer : BlockEntityRenderer
{
    private const float RightAngle = 90.0f;
    private const float Pivot = 1.0f / 16.0f - 0.5f;

    private static readonly SpinningPart s_handle = new("block/analog_lever/handle", Direction.UP);
    private static readonly SpinningPart s_indicator = new("block/analog_lever/indicator", Direction.UP);

    internal static void Load(ModelLoadingContext context)
    {
        s_handle.Request(context);
        s_indicator.Request(context);
    }

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var lever = (AnalogLeverBlockEntity)blockEntity;
        BlockState state = lever.Level.GetBlockState(lever.Pos);
        if (breakProgress >= 0 || state.GetBlock() is not AnalogLeverBlock)
            return;
        float strength = lever.GetShown(a) / AnalogLeverBlockEntity.Strongest;
        BindTexture(Textures.BlocksLocation);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x + 0.5f, (float)y + 0.5f, (float)z + 0.5f);
        GlStateManager.Rotatef(-AnalogLeverBlock.FacingOf(state).ToYRot(), 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(GetTilt(AnalogLeverBlock.FaceOf(state)), 1.0f, 0.0f, 0.0f);
        RedstoneGlow.Begin(strength);
        s_indicator.DrawHere(Direction.UP);
        RedstoneGlow.End();
        GlStateManager.Translatef(0.0f, Pivot, 0.0f);
        GlStateManager.Rotatef(strength * RightAngle, 1.0f, 0.0f, 0.0f);
        GlStateManager.Translatef(0.0f, -Pivot, 0.0f);
        s_handle.DrawHere(Direction.UP);
        GlStateManager.PopMatrix();
    }

    private static float GetTilt(AttachFace face)
    {
        if (face == GrindstoneBlock.Floor)
            return 0.0f;
        return face == GrindstoneBlock.Wall ? RightAngle : 2.0f * RightAngle;
    }
}
