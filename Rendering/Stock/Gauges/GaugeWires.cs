using System.Collections.Generic;
using ArcCreate.Stock.Gauges;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Stock.Gauges;

internal static class GaugeWires
{
    private const int DisplayColour = 0x3C9852;
    private const int PoweredColour = 0xEF0000;
    private const int UnpoweredColour = 0x580101;
    private const int IdleColour = 0x888898;
    private const int SentColour = 0xEAF2EC;
    private const int RefusedColour = 0xE5654B;
    private const float LinkHeight = 0.5f;
    private const float HeightUnit = 1.0f / 512.0f;
    private const float SideHeight = 0.125f;
    private const float PanelMiddle = 0.25f;
    private const float FullChannel = 255.0f;

    internal static void Draw(GaugePanel panel, GaugeFrame frame, float partialTicks)
    {
        if (panel.Inputs.Count + panel.Links.Count == 0)
            return;
        GlStateManager.DisableLighting();
        float glow = panel.Bulb.Get(partialTicks);
        bool isMoving = !panel.LacksAddress && !panel.Stock.IsWaiting && !panel.Stock.IsEnough && !panel.IsPaused;
        foreach (GaugeWire wire in panel.Inputs)
        {
            (int colour, float height) = GetInputLook(panel, wire, glow);
            SetColour(colour);
            Draw(wire.GetPath(panel.Level, frame, panel.Place), height, false, false, isMoving);
        }

        foreach (GaugeWire wire in panel.Links)
            if (GaugeLinks.Find(panel.Level, wire.From.Pos) is { } link)
            {
                SetColour(link.IsRedstone ? GetSignalColour(panel, link) : DisplayColour);
                Draw(wire.GetPath(panel.Level, frame, panel.Place), link.IsRedstone ? LinkHeight : 0.0f,
                    !link.FeedsGauges, !link.IsRedstone, false);
            }

        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.EnableLighting();
    }

    private static int GetSignalColour(GaugePanel panel, IGaugeLink link)
    {
        if (link.FeedsGauges)
            return panel.IsPaused ? PoweredColour : UnpoweredColour;
        return !panel.IsActive ? IdleColour : panel.Stock.IsEnough ? PoweredColour : UnpoweredColour;
    }

    private static (int Colour, float Height) GetInputLook(GaugePanel panel, GaugeWire wire, float glow)
    {
        GaugeStock stock = panel.Stock;
        float height = stock.IsPromised ? 2.0f : stock.IsEnough ? 1.0f : 3.0f;
        if (panel.IsPaused || stock.IsWaiting || glow <= 0.0f || stock.IsEnough)
            return (panel.Colour, height);
        float share = 1.0f - (1.0f - glow) * (1.0f - glow);
        if (!stock.IsPromised)
            height += (wire.IsFailing ? 2.0f : 1.0f) * share;
        return (NixieGlow.Mix(panel.Colour, wire.IsFailing ? RefusedColour : SentColour, share), height);
    }

    private static void Draw(List<Direction> path, float height, bool isReversed, bool isDotted, bool isMoving)
    {
        float x = PanelMiddle;
        float z = PanelMiddle;
        for (int i = 0; i < path.Count; i++)
        {
            Direction side = path[i];
            float nextX = x + side.StepX * GaugeSlots.Spacing;
            float nextZ = z + side.StepZ * GaugeSlots.Spacing;
            bool isArrow = i == (isReversed ? path.Count - 1 : 0);
            GlStateManager.PushMatrix();
            GlStateManager.Translatef(isReversed ? x : nextX, (height + side.Data2D % 2 * SideHeight) * HeightUnit,
                isReversed ? z : nextZ);
            GaugeParts.GetWire(isReversed ? side : side.GetOpposite(), isDotted, isArrow, isMoving)
                .DrawHere(Direction.UP);
            GlStateManager.PopMatrix();
            x = nextX;
            z = nextZ;
        }
    }

    private static void SetColour(int colour)
    {
        GlStateManager.Color4f((colour >> 16 & 0xFF) / FullChannel, (colour >> 8 & 0xFF) / FullChannel,
            (colour & 0xFF) / FullChannel, 1.0f);
    }
}
