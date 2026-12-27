using System;
using System.Collections.Generic;
using Arc.Api.Client.Event.Lifecycle;
using ArcCreate.Equipment.Toolboxes;
using ArcCreate.Rendering;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Components.Touch;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Input;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Platform;

namespace ArcCreate.Screens;

internal static class ToolbeltButton
{
    private const int CheckInterval = 10;
    private const int PlacesFromRight = 3;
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
    private static readonly GuiRegion s_icon = GuiSheet.GetIcon(11, 3);
    private static readonly List<ToolboxBlockEntity> s_found = new();
    private static readonly MenuFrame s_frame =
        new() { MinWidth = MenuFrame.CompactWidth, MinHeight = MenuFrame.CompactHeight };

    private static LocalPlayer s_player;
    private static int s_ticks;

    internal static void Register() => ClientTickEvents.EndClientTick.Register(Check);

    internal static bool Press(MenuRect area, float x, float y)
    {
        if (s_player == null)
            return false;
        Locate(area, out float centreX, out float centreY, out float size);
        float reach = size / 2.0f + HitMargin;
        float dx = x - centreX;
        float dy = y - centreY;
        if (dx * dx + dy * dy > reach * reach)
            return false;
        ToolbeltKey.Open(s_player);
        return true;
    }

    internal static void Draw(Minecraft game)
    {
        if (s_player == null)
            return;
        int pad = s_player.UserIndex;
        s_frame.Fit((int)ConsoleUIController.Instance.GetMenuViewport(pad), pad);
        using var painter = new MenuPainter(game.Gui, game.Font, s_frame);
        s_frame.Begin();
        GlStateManager.DisableDepthTest();
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(BlendSource, BlendTarget);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        Locate(s_frame.SafeArea(), out float x, out float y, out float size);
        float fade = MathF.Max(GameSettings.GetGameSettings(pad, GameSetting.InterfaceOpacity), LeastOpacity);
        float alpha = IdleAlpha * MathF.Min(fade / FullOpacity, 1.0f);
        float half = size / 2.0f;
        painter.Image(TouchArt.Texture(TouchArtId.Blank), x - half, y - half, x + half, y + half, 0.0f, 0.0f, 1.0f,
            1.0f, MenuPainter.WithAlpha(White, alpha));
        float icon = size * IconShare;
        GuiSheet.Icons.Draw(painter, s_icon, x - icon / 2.0f, y - icon / 2.0f, icon / s_icon.Width, alpha);
        s_frame.End();
    }

    private static void Check(Minecraft game)
    {
        if (++s_ticks % CheckInterval != 0)
            return;
        s_player = null;
        foreach (LocalPlayer player in game.LocalPlayers)
            if (player is { UserIndex: >= 0 } && C4JInput.Instance.UsesTouch(player.UserIndex) && IsWanted(player))
                s_player = player;
    }

    private static bool IsWanted(LocalPlayer player)
    {
        if (player.IsSpectator())
            return false;
        if (Toolbelts.FindLink(player, player.Inventory.Selected) != null)
            return true;
        Toolbelts.FindNearby(player, s_found, 1);
        bool hasToolbox = s_found.Count > 0;
        s_found.Clear();
        return hasToolbox;
    }

    private static void Locate(MenuRect area, out float x, out float y, out float size)
    {
        size = Size * s_scales[GameSettings.GetGameSettings(s_player.UserIndex, GameSetting.TouchSize) %
                               s_scales.Length];
        x = area.X1 - Corner - PlacesFromRight * (size + Gap);
        y = area.Y0 + Corner;
    }
}
