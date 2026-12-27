using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Gauges;
using ArcCreate.Ponder.Elements;
using ArcCreate.Ponder.Playback;
using ArcCreate.Rendering;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Hud;
using ConsolesForever.Client.Input;
using ConsolesForever.Core;
using ConsolesForever.Platform;
using ConsolesForever.Util.Text;

namespace ArcCreate.Ponder.Drawing;

internal sealed class WindowPainter
{
    private const uint White = 0xFFFFFFFF;
    private const uint Opaque = 0xFF000000;
    private const int Cream = 0xFFFFDD;
    private const int LineHeight = 10;
    private const float Padding = 4.0f;
    private const float EdgeRoom = 4.0f;
    private const int WidestText = 180;
    private const float LeastTextShare = 0.4f;
    private const float FarthestShare = 6.0f / 8.0f;
    private const float NearestShare = 5.0f / 8.0f;
    private const float TextSpread = 100.0f;
    private const float TextRise = 10.0f;
    private const float NearDistance = 50.0f;
    private const float FreeHeight = 200.0f;
    private const float FreeRise = 8.0f;
    private const float LineWidth = 1.0f;
    private const float PointerReach = 9.0f;
    private const float PointerSize = 4.0f;
    private const float SlideDistance = 10.0f;
    private const float PartHeight = 16.0f;
    private const float PartGap = 3.0f;
    private const float IconScale = 1.0f;

    private static readonly HudPainter s_items = new();

    private readonly Dictionary<TextWindow, TextBlock> _texts = new();

    internal void Draw(MenuPainter painter, int pad, SceneStage stage, MenuRect area, float scale, float partialTicks)
    {
        for (int i = 0; i < stage.Windows.Count; i++)
        {
            WindowElement window = stage.Windows[i];
            float fade = window.GetFade(partialTicks);
            if (!window.IsVisible || fade <= 0.0f)
                continue;
            if (window is TextWindow text)
                DrawText(painter, pad, text, stage.Camera, area, scale, fade, partialTicks);
            else if (window is InputWindow input && input.Target is { } target)
                DrawInput(painter, pad, input, Find(stage.Camera, target, area, scale, partialTicks), area, fade);
        }
    }

    private static (float X, float Y) Find(SceneCamera camera, Vector3d target, MenuRect area, float scale,
        float partialTicks)
    {
        (float x, float y) = camera.Project(target, partialTicks);
        return ((area.X0 + area.X1) / 2.0f + x * scale, (area.Y0 + area.Y1) / 2.0f + y * scale);
    }

    private void DrawText(MenuPainter painter, int pad, TextWindow window, SceneCamera camera, MenuRect area,
        float scale, float fade, float partialTicks)
    {
        float width = area.X1 - area.X0;
        float middleX = (area.X0 + area.X1) / 2.0f;
        float middleY = (area.Y0 + area.Y1) / 2.0f;
        (float X, float Y) at = window.Target is { } target
            ? Find(camera, target, area, scale, partialTicks)
            : (middleX, middleY + (window.FreeHeight - FreeHeight / 2.0f) * scale - FreeRise);
        float spread = (middleY - at.Y - TextRise) / TextSpread;
        float x = width * (FarthestShare + (NearestShare - FarthestShare) * Math.Min(spread * spread, 1.0f));
        if (window.IsNearTarget)
            x = Math.Min(x, at.X - area.X0 + NearDistance * scale);
        TextBlock block = GetText(pad, window, (int)Math.Min(Math.Max(width - x - EdgeRoom - 2.0f * Padding,
            width * LeastTextShare), WidestText));
        float height = block.Lines.Count * LineHeight - 1 + 2.0f * Padding;
        float boxWidth = block.Width + 2.0f * Padding;
        float left = MathF.Floor(Math.Max(area.X0 + EdgeRoom, Math.Min(area.X0 + x, area.X1 - EdgeRoom - boxWidth)));
        float top = MathF.Floor(Math.Clamp(at.Y, area.Y0 + EdgeRoom,
            Math.Max(area.Y0 + EdgeRoom, area.Y1 - EdgeRoom - height)));
        uint colour = Opaque | (uint)ColourMix.Mix((int)window.Colour, Cream, 0.5f);
        if (window.Target != null)
            DrawPointer(painter, at.X, at.Y, left, top, boxWidth, MenuPainter.WithAlpha(colour, fade));
        MenuLegacyArt.DescriptionPanel(painter, left, top, left + boxWidth, top + height, fade);
        painter.Rect(left, top, left + LineWidth, top + height, MenuPainter.WithAlpha(colour, fade));
        for (int i = 0; i < block.Lines.Count; i++)
            painter.Text(block.Lines[i], (int)(left + Padding), (int)(top + Padding) + i * LineHeight,
                MenuPainter.WithAlpha(colour, fade), true);
    }

    private static void DrawPointer(MenuPainter painter, float x, float y, float left, float top, float width,
        uint colour)
    {
        float elbow = top + Padding;
        float end = x < left ? left : Math.Min(x, left + width);
        painter.Rect(Math.Min(x, end), y, Math.Max(x, end) + LineWidth, y + LineWidth, colour);
        if (elbow < y)
            painter.Rect(end, elbow, end + LineWidth, y, colour);
        painter.Rect(x - LineWidth, y - LineWidth, x + 2.0f * LineWidth, y + 2.0f * LineWidth, colour);
    }

    private TextBlock GetText(int pad, TextWindow window, int room)
    {
        bool isForMouse = C4JInput.Instance.UsesKeyboard(pad);
        if (_texts.TryGetValue(window, out TextBlock block) && block.Room == room && block.IsForMouse == isForMouse)
            return block;
        block = new TextBlock(window, room, isForMouse);
        _texts[window] = block;
        return block;
    }

    private static void DrawInput(MenuPainter painter, int pad, InputWindow window, (float X, float Y) at,
        MenuRect area, float fade)
    {
        float width = DrawParts(painter, pad, window, 0.0f, 0.0f, fade, false);
        if (width <= 0.0f)
            return;
        float boxWidth = width + 2.0f * Padding;
        const float height = PartHeight + 2.0f * Padding;
        float slide = SlideDistance * (1.0f - fade);
        (float across, float down) = window.Side switch
        {
            PointFrom.Down => (0.0f, -1.0f),
            PointFrom.Up => (0.0f, 1.0f),
            PointFrom.Right => (-1.0f, 0.0f),
            _ => (1.0f, 0.0f)
        };
        float x = at.X + across * (PointerReach + slide + boxWidth / 2.0f) - boxWidth / 2.0f;
        float y = at.Y + down * (PointerReach + slide + height / 2.0f) - height / 2.0f;
        x = MathF.Floor(Math.Clamp(x, area.X0 + EdgeRoom, Math.Max(area.X0 + EdgeRoom,
            area.X1 - EdgeRoom - boxWidth)));
        y = MathF.Floor(Math.Clamp(y, area.Y0 + EdgeRoom, area.Y1 - EdgeRoom - height));
        MenuLegacyArt.DescriptionPanel(painter, x, y, x + boxWidth, y + height, fade);
        DrawArrow(painter, at.X + across * (PointerReach + slide), at.Y + down * (PointerReach + slide), across, down,
            MenuPainter.WithAlpha(White, fade));
        DrawParts(painter, pad, window, x + Padding, y + Padding, fade, true);
    }

    private static void DrawArrow(MenuPainter painter, float x, float y, float across, float down, uint colour)
    {
        for (float step = 0.0f; step < PointerSize; step++)
        {
            float reach = PointerSize - step - 0.5f;
            float middleX = x - across * step;
            float middleY = y - down * step;
            if (across == 0.0f)
                painter.Rect(x - reach, middleY - 0.5f, x + reach, middleY + 0.5f, colour);
            else
                painter.Rect(middleX - 0.5f, y - reach, middleX + 0.5f, y + reach, colour);
        }
    }

    private static float DrawParts(MenuPainter painter, int pad, InputWindow window, float x, float y, float fade,
        bool isDrawn)
    {
        float width = 0.0f;
        if (window.NeedsControl)
            width += DrawAction(painter, pad, ControllerActionId.Sprint, StringId.ControlName + "11", x, y, fade,
                isDrawn) + PartGap;
        if (window.NeedsSneaking)
            width += DrawAction(painter, pad, ControllerActionId.Sneak, "arccreate.ponder.sneak", x + width, y, fade,
                isDrawn) + PartGap;
        if (window.Kind == InputKind.Use)
            width += DrawAction(painter, pad, ControllerActionId.Use, "arccreate.ponder.use", x + width, y, fade,
                isDrawn) + PartGap;
        else if (window.Kind == InputKind.Attack)
            width += DrawAction(painter, pad, ControllerActionId.Action, "arccreate.ponder.hit", x + width, y, fade,
                isDrawn) + PartGap;
        else if (window.Kind == InputKind.Scroll)
            width += DrawWord(painter, "arccreate.ponder.adjust", x + width, y, fade, isDrawn) + PartGap;
        if (window.Icon is { } icon)
        {
            GuiRegion region = GuiSheet.GetIcon(icon.Column, icon.Row);
            if (isDrawn)
                GuiSheet.Icons.Draw(painter, region, x + width, y, IconScale, fade);
            width += PartHeight + PartGap;
        }

        if (!window.Item.IsEmpty())
        {
            if (isDrawn)
            {
                s_items.BeginItems();
                s_items.DrawItem(window.Item, x + width, y, fade, false);
                s_items.EndItems();
            }

            width += PartHeight + PartGap;
        }

        return Math.Max(0.0f, width - PartGap);
    }

    private static float DrawAction(MenuPainter painter, int pad, ControllerActionId action, string word, float x,
        float y, float fade, bool isDrawn)
    {
        if (C4JInput.Instance.UsesTouch(pad))
            return DrawWord(painter, word, x, y, fade, isDrawn);
        uint button = (uint)GameSettings.GetInputButton(pad, false, action);
        float width = UIMenuGlyphs.MenuDrawActionGlyph(painter, pad, (int)action, button, x,
            y + (PartHeight - UIMenuGlyphs.MenuGlyphHeight) / 2.0f, fade, isDrawn);
        return width > 0.0f ? width : DrawWord(painter, word, x, y, fade, isDrawn);
    }

    private static float DrawWord(MenuPainter painter, string key, float x, float y, float fade, bool isDrawn)
    {
        string word = L10N.GetString(key);
        if (isDrawn)
            painter.Text(word, (int)x, (int)(y + (PartHeight - LineHeight) / 2.0f) + 1,
                MenuPainter.WithAlpha(White, fade), true);
        return painter.Width(word);
    }
}
