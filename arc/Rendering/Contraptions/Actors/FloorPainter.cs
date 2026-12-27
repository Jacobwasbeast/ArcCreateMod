using System;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Controls;
using ArcCreate.Contraptions.Elevators;
using ArcCreate.Decoration;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Rendering.Contraptions.Actors;

internal sealed class FloorPainter : ActorPainter
{
    private const float FullBright = 240.0f;
    private const float PanelPitch = 67.5f;
    private const float PanelLeft = 0.4f;
    private const float PanelTop = 1.125f;
    private const float PanelDepth = -0.25f;
    private const float NameRise = 0.15f;
    private const float DetailLeft = -0.0635f;
    private const float DetailRise = 0.06f;
    private const int LeastNameWidth = 12;
    private const int LeastDetailWidth = 55;
    private const float NameSize = 5.0f;
    private const float DetailSize = 3.0f;
    private const float WidthTrim = 0.5f;
    private const float LineHeight = 8.0f;
    private const float ShadowOffset = 0.5f;
    private const float ShadowDepth = -1.0f / 16.0f;
    private const float ButtonTravel = 1.0f / 24.0f;
    private const float FlickerShare = 0.25f;
    private const double NameRange = 100.0;
    private const double DetailRange = 20.0;

    private uint _seed = 1;

    internal override void Draw(ActorContext context, float partialTicks)
    {
        if (context.Contraption is not ElevatorContraption cabin || cabin.FindShownFloor() is not { } floor)
            return;
        double distance = MeasureDistance(context);
        if (distance >= NameRange)
            return;
        NixieGlow glow = NixieGlow.Get(cabin.HasArrived ? DyeColor.White : DyeColor.Orange);
        int color = glow.Flicker(Jitter.Next(ref _seed) * FlickerShare);
        float depth = PanelDepth;
        if (context.FindShown() is ControlsBlockEntity shown)
            depth -= ButtonTravel * shown.GetButton(partialTicks);
        BlockPos pos = context.Block.Pos;
        Direction facing = HorizontalBlock.FacingOf(context.State);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(pos.X + 0.5f, pos.Y, pos.Z + 0.5f);
        GlStateManager.Rotatef(-facing.ToYRot(), 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(PanelLeft - 0.5f, PanelTop, 0.0f);
        GlStateManager.Rotatef(-PanelPitch, 1.0f, 0.0f, 0.0f);
        GlStateManager.DisableLighting();
        GlStateManager.MultiTexCoord2f(FullBright, FullBright);
        DrawLine(floor.ShortName, 0.0f, NameRise, depth, LeastNameWidth, NameSize, color, glow.Darkest);
        if (distance < DetailRange)
            DrawLine(floor.LongName, DetailLeft, DetailRise, depth, LeastDetailWidth, DetailSize, color, null);
        GlStateManager.EnableLighting();
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.PopMatrix();
    }

    private static double MeasureDistance(ActorContext context)
    {
        if (context.Position is not { } at || Minecraft.GetInstance().CameraEntity is not { } camera)
            return 0.0;
        double x = at.X - camera.X;
        double y = at.Y - camera.Y - camera.GetEyeHeight();
        double z = at.Z - camera.Z;
        return x * x + y * y + z * z;
    }

    private static void DrawLine(string text, float x, float y, float z, int leastWidth, float size, int color,
        int? shadow)
    {
        if (string.IsNullOrWhiteSpace(text))
            return;
        Font font = Minecraft.GetInstance().Font;
        int textWidth = font.Width(text);
        int width = Math.Max(textWidth, leastWidth);
        float scale = 1.0f / (size * (width - WidthTrim));
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x, y, z);
        GlStateManager.Scalef(scale, -scale, scale);
        GlStateManager.Translatef((width - textWidth) / 2, (width - LineHeight) / 2.0f, 0.0f);
        font.Draw(text, 0, 0, color);
        if (shadow is { } dark)
        {
            GlStateManager.Translatef(ShadowOffset, ShadowOffset, ShadowDepth);
            font.Draw(text, 0, 0, dark);
        }

        GlStateManager.PopMatrix();
    }
}
