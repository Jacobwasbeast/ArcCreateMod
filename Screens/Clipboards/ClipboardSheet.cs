using System;
using ArcCreate.Rendering;
using ConsolesForever.Client.Gui.Components;

namespace ArcCreate.Screens.Clipboards;

internal readonly struct ClipboardSheet
{
    internal const float Width = 208.0f;
    internal const float ButtonSize = 24.0f;

    private const int ArtLeft = 23;
    private const int ArtTop = 1;
    private const int ArtBottom = 255;
    private const int TopHeight = 60;
    private const int BottomHeight = 40;
    private const float RowsLeft = 20.0f;
    private const float RowsRight = 194.0f;
    private const float RowsTop = 44.0f;
    private const float RowsBottom = 28.0f;
    private const float FooterHeight = 27.0f;
    private const float ArrowWidth = 23.0f;
    private const float ArrowInset = 28.0f;
    private const float Margin = 8.0f;
    private const float ButtonGap = 6.0f;
    private const float ShadePad = 2.0f;
    private const uint ShadeColour = 0x96000000;

    private readonly float _height;

    internal ClipboardSheet(MenuFrame frame)
    {
        _height = Math.Min(ArtBottom - ArtTop, frame.Bottom - Margin * 2.0f);
        Left = MathF.Floor((frame.Width - Width) / 2.0f);
        Top = MathF.Floor(frame.CentredTop(_height, Margin));
    }

    internal float Left { get; }
    internal float Top { get; }
    internal float Bottom => Top + _height;
    internal float Right => Left + Width;
    internal float ListLeft => Left + RowsLeft;
    internal float ListRight => Left + RowsRight;
    internal float ListTop => Top + RowsTop;

    internal float ListHeight =>
        MathF.Floor((_height - RowsTop - RowsBottom) / ClipboardRows.Pitch) * ClipboardRows.Pitch;

    internal float FooterY => Bottom - FooterHeight;
    internal float ArrowY => FooterY + 1.0f;
    internal float PreviousX => Left + ArrowInset;
    internal float NextX => Right - ArrowInset - ArrowWidth;
    internal float Centre => Left + Width / 2.0f;
    internal float ButtonX => Right + ButtonGap;
    internal float ButtonY => Bottom - ButtonSize - Margin;

    internal bool IsOnList(float x, float y)
    {
        return x >= ListLeft && x < ListRight && y >= ListTop && y < ListTop + ListHeight;
    }

    internal bool IsOnArrow(float x, float y, bool isNext)
    {
        float left = isNext ? NextX : PreviousX;
        return x >= left && x < left + ArrowWidth && y >= FooterY && y < Bottom;
    }

    internal bool IsOnButton(float x, float y)
    {
        return x >= ButtonX && x < ButtonX + ButtonSize && y >= ButtonY && y < ButtonY + ButtonSize;
    }

    /// <summary>Matches the keyboard's shade, which leaves a plain rectangle around the board's uneven edge.</summary>
    internal void DrawShade(MenuPainter painter)
    {
        painter.Rect(Left - ShadePad, Top - ShadePad, Right + ShadePad, Bottom + ShadePad, ShadeColour);
    }

    internal void Draw(MenuPainter painter)
    {
        int middle = (int)_height - TopHeight - BottomHeight;
        DrawPart(painter, ArtTop, TopHeight, Top);
        DrawPart(painter, ArtTop + TopHeight, middle, Top + TopHeight);
        DrawPart(painter, ArtBottom - BottomHeight, BottomHeight, Bottom - BottomHeight);
    }

    private void DrawPart(MenuPainter painter, int artY, int height, float y)
    {
        GuiSheet.Clipboard.Draw(painter, new GuiRegion(ArtLeft, artY, (int)Width, height), Left, y);
    }
}
