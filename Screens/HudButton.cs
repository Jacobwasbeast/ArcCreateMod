using System;
using ArcCreate.Rendering;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Components.Touch;
using ConsolesForever.Client.Players;

namespace ArcCreate.Screens;

internal sealed class HudButton : TouchButton
{
    private const int AlphaShift = 24;
    private const float FullAlpha = 255.0f;

    private readonly GuiRegion _icon;
    private readonly Action<LocalPlayer> _pressed;

    internal HudButton(GuiRegion icon, Action<LocalPlayer> pressed)
    {
        _icon = icon;
        _pressed = pressed;
    }

    internal LocalPlayer Player { get; set; }

    public override bool IsShown(LocalPlayer player) => Player == player;

    public override void Pressed(LocalPlayer player) => _pressed(player);

    public override void DrawIcon(MenuPainter painter, float x, float y, float size, uint colour)
    {
        GuiSheet.Icons.Draw(painter, _icon, x, y, size / _icon.Width,
            (colour >> AlphaShift) / FullAlpha);
    }
}
