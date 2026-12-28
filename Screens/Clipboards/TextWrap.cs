using System.Collections.Generic;
using ConsolesForever.Client.Gui;

namespace ArcCreate.Screens.Clipboards;

internal static class TextWrap
{
    private const char LineBreak = '\n';

    internal static void Split(Font font, string text, int width, List<string> lines)
    {
        lines.Clear();
        int start = 0;
        while (start < text.Length)
        {
            int end = FindEnd(font, text, start, width);
            lines.Add(text[start..end].TrimEnd(LineBreak));
            start = end;
        }

        if (lines.Count == 0)
            lines.Add("");
    }

    private static int FindEnd(Font font, string text, int start, int width)
    {
        int end = start + 1;
        int lastSpace = -1;
        while (end < text.Length)
        {
            if (text[end - 1] == LineBreak)
                return end;
            if (text[end - 1] == ' ')
                lastSpace = end;
            if (text[end] != ' ' && font.Width(text[start..(end + 1)]) > width)
                return lastSpace > start ? lastSpace : end;
            end++;
        }

        return end;
    }
}
