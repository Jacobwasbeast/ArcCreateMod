using System;
using System.Collections.Generic;
using ArcCreate.Equipment.Goggles.Info;
using ConsolesForever.Client.Gui.Components;

namespace ArcCreate.Rendering.Equipment;

internal sealed class InfoLayout
{
    private const int LineHeight = 10;
    private const int TextHeight = 8;
    private const int IndentWidth = 4;

    private readonly InfoText _text = new();

    internal int Width { get; private set; }
    internal int Height => _text.Lines.Count * LineHeight + TextHeight - LineHeight;
    internal bool IsEmpty => _text.Lines.Count == 0;

    internal void Arrange(InfoText source, MenuPainter painter, int widest)
    {
        _text.Clear();
        Width = 0;
        foreach (InfoLine line in source.Lines)
        {
            if (line.Wraps)
                Wrap(line, painter, widest);
            else
                Copy(line, painter);
        }
    }

    internal void Draw(MenuPainter painter, int left, int top, float alpha)
    {
        int y = top;
        foreach (InfoLine line in _text.Lines)
        {
            int x = left + line.Indent * IndentWidth;
            foreach (InfoSpan span in line.Spans)
            {
                painter.Text(span.Text, x, y, MenuPainter.WithAlpha(span.Colour, alpha), true);
                x += painter.Width(span.Text);
            }

            y += LineHeight;
        }
    }

    private void Copy(InfoLine line, MenuPainter painter)
    {
        InfoLine copy = _text.Take(line.Indent, false);
        int width = line.Indent * IndentWidth;
        foreach (InfoSpan span in line.Spans)
        {
            Say(copy, span.Text, span.Colour, painter);
            width += painter.Width(span.Text);
        }

        Width = Math.Max(Width, width);
    }

    private void Wrap(InfoLine line, MenuPainter painter, int widest)
    {
        InfoLine row = _text.Take(line.Indent, false);
        int width = 0;
        foreach (InfoSpan span in line.Spans)
        {
            int start = 0;
            while (start < span.Text.Length)
            {
                int space = span.Text.IndexOf(' ', start);
                int end = space < 0 ? span.Text.Length : space + 1;
                string word = span.Text[start..end];
                int wordWidth = painter.Width(word);
                if (width > 0 && width + painter.Width(word.TrimEnd()) > widest)
                {
                    row = _text.Take(line.Indent, false);
                    width = 0;
                }

                Say(row, word, span.Colour, painter);
                width += wordWidth;
                Width = Math.Max(Width, width);
                start = end;
            }
        }
    }

    private static void Say(InfoLine line, string text, uint colour, MenuPainter painter)
    {
        List<InfoSpan> spans = line.Spans;
        uint readable = MenuLegacyArt.DescriptionText(painter, colour);
        if (spans.Count > 0 && spans[^1].Colour == readable)
            spans[^1] = new InfoSpan(spans[^1].Text + text, readable);
        else
            line.Say(text, readable);
    }
}
