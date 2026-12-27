using System;
using ArcCreate.Rendering;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Components.Touch;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Input;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcCreate.Screens;

internal sealed class HudButton
{
    private const float Size = 30.0f;
    private const float Gap = 8.0f;
    private const float Corner = 24.0f;
    private const float HitMargin = 6.0f;
    private const float IconShare = 0.6f;
    private const float IdleAlpha = 0.5f;
    private const float LeastOpacity = 30.0f;
    private const float FullOpacity = 80.0f;
    private const uint White = 0xFFFFFFFF;
    private const int BlendSource = 4;
    private const int BlendTarget = 5;

    private static readonly float[] s_scales = { 0.85f, 1.0f, 1.2f };

    private readonly GuiRegion _icon;
    private readonly int _placesFromRight;
    private readonly MenuFrame _frame =
        new() { MinWidth = MenuFrame.CompactWidth, MinHeight = MenuFrame.CompactHeight };

    internal HudButton(GuiRegion icon, int placesFromRight)
    {
        _icon = icon;
        _placesFromRight = placesFromRight;
    }

    internal LocalPlayer Player { get; set; }

    internal bool Contains(MenuRect area, float x, float y)
    {
        if (Player == null)
            return false;
        Locate(area, out float centreX, out float centreY, out float size);
        float reach = size / 2.0f + HitMargin;
        float dx = x - centreX;
        float dy = y - centreY;
        return dx * dx + dy * dy <= reach * reach;
    }

    internal void Draw(Minecraft game)
    {
        if (Player == null)
            return;
        int pad = Player.UserIndex;
        _frame.Fit((int)ConsoleUIController.Instance.GetMenuViewport(pad), pad);
        using var painter = new MenuPainter(game.Gui, game.Font, _frame);
        _frame.Begin();
        GlStateManager.DisableDepthTest();
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(BlendSource, BlendTarget);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        Locate(_frame.SafeArea(), out float x, out float y, out float size);
        float fade = MathF.Max(GameSettings.GetGameSettings(pad, GameSetting.InterfaceOpacity), LeastOpacity);
        float alpha = IdleAlpha * MathF.Min(fade / FullOpacity, 1.0f);
        float half = size / 2.0f;
        painter.Image(TouchArt.Texture(TouchArtId.Blank), x - half, y - half, x + half, y + half, 0.0f, 0.0f, 1.0f,
            1.0f, MenuPainter.WithAlpha(White, alpha));
        float icon = size * IconShare;
        GuiSheet.Icons.Draw(painter, _icon, x - icon / 2.0f, y - icon / 2.0f, icon / _icon.Width, alpha);
        _frame.End();
    }

    private void Locate(MenuRect area, out float x, out float y, out float size)
    {
        size = Size * s_scales[GameSettings.GetGameSettings(Player.UserIndex, GameSetting.TouchSize) %
                               s_scales.Length];
        x = area.X1 - Corner - _placesFromRight * (size + Gap);
        y = area.Y0 + Corner;
    }
}
