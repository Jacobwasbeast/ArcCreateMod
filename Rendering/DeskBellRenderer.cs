using System;
using Arc.Api.Client.Models;
using ArcCreate.Decoration.Bells;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class DeskBellRenderer : BlockEntityRenderer
{
    private const float RightAngle = 90.0f;
    private const float PressDepth = 0.75f / 16.0f;
    private const float WobbleFade = 1.25f;
    private const float WobbleReach = 8.0f;
    private const float WobblePace = 4.0f * MathF.PI;
    private const float BellScale = 0.995f;

    private static readonly SpinningPart s_plunger = new("block/desk_bell/plunger", Direction.UP);
    private static readonly SpinningPart s_bell = new("block/desk_bell/bell", Direction.UP);

    internal static void Load(ModelLoadingContext context)
    {
        s_plunger.Request(context);
        s_bell.Request(context);
    }

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var bell = (DeskBellBlockEntity)blockEntity;
        BlockState state = bell.Level.GetBlockState(bell.Pos);
        if (breakProgress >= 0 || state.GetBlock() is not DeskBellBlock || !DeskBellBlock.IsPressed(state))
            return;
        float strength = bell.GetStrength(a);
        float dip = MathF.Max(strength - 0.5f, 0.0f) - 0.5f;
        float press = 1.0f - 4.0f * dip * dip;
        float wobble = MathF.Pow(strength, WobbleFade) * WobbleReach;
        float phase = strength * WobblePace + bell.WobbleStart;
        Direction facing = DeskBellBlock.FacingOf(state);
        BindTexture(Textures.BlocksLocation);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x + 0.5f, (float)y + 0.5f, (float)z + 0.5f);
        if (facing.Axis != DirectionAxis.Y)
            GlStateManager.Rotatef(-facing.ToYRot(), 0.0f, 1.0f, 0.0f);
        if (facing != Direction.UP)
            GlStateManager.Rotatef(facing == Direction.Down ? RightAngle * 2.0f : RightAngle, 1.0f, 0.0f, 0.0f);
        s_plunger.Draw(-0.5f, -0.5f - press * PressDepth, -0.5f, Direction.UP, DirectionAxis.Y, 0.0f);
        GlStateManager.Rotatef(wobble * MathF.Sin(phase), 1.0f, 0.0f, 0.0f);
        GlStateManager.Rotatef(wobble * MathF.Cos(phase), 0.0f, 0.0f, 1.0f);
        GlStateManager.Scalef(BellScale, BellScale, BellScale);
        s_bell.Draw(-0.5f, -0.5f, -0.5f, Direction.UP, DirectionAxis.Y, 0.0f);
        GlStateManager.PopMatrix();
    }
}
