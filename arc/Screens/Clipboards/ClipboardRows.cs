using System;
using System.Collections.Generic;
using ArcCreate.Equipment.Clipboards;
using ConsolesForever.Client;

namespace ArcCreate.Screens.Clipboards;

internal sealed class ClipboardRows
{
    internal const float LineHeight = 9.0f;
    internal const float IconRoom = 16.0f;

    internal const float Pitch = LineHeight + Gap;
    private const float Gap = 3.0f;
    private const int TextWidth = 150;
    private const float LongestPage = 185.0f;

    private readonly List<List<string>> _lines = new();
    private readonly List<string> _sources = new();
    private readonly List<string> _measured = new();

    private int _typedRow = -1;

    internal List<string> this[int row] => _lines[row];

    internal static float GetIndent(ClipboardEntry entry) => entry.Icon.IsEmpty() ? 0.0f : IconRoom;

    internal float GetHeight(int row) => Measure(_lines[row].Count);

    internal float GetTop(int row)
    {
        float top = 0.0f;
        for (int above = 0; above < row; above++)
            top += GetHeight(above);
        return top;
    }

    internal int Find(float y, int count)
    {
        float bottom = 0.0f;
        for (int row = 0; row < count; row++)
        {
            bottom += GetHeight(row);
            if (y < bottom)
                return row;
        }

        return count;
    }

    internal void Measure(List<ClipboardEntry> entries, int typedRow, string typed)
    {
        while (_lines.Count < entries.Count)
        {
            _lines.Add(new List<string>());
            _sources.Add(null);
        }

        for (int row = 0; row < entries.Count; row++)
        {
            string source = row == typedRow ? typed : entries[row].Text;
            if (ReferenceEquals(source, _sources[row]) && row != typedRow && row != _typedRow)
                continue;
            _sources[row] = source;
            TextWrap.Split(Minecraft.GetInstance().Font, row == typedRow ? typed : entries[row].Shown,
                GetWidth(entries[row]), _lines[row]);
        }

        _typedRow = typedRow;
    }

    internal bool Fits(List<ClipboardEntry> entries, int changedRow, string changed)
    {
        float height = 0.0f;
        for (int row = 0; row < Math.Max(entries.Count, changedRow + 1); row++)
        {
            string text = row == changedRow ? changed : entries[row].Shown;
            TextWrap.Split(Minecraft.GetInstance().Font, text,
                row < entries.Count ? GetWidth(entries[row]) : TextWidth, _measured);
            height += Measure(_measured.Count);
        }

        return height < LongestPage;
    }

    private static float Measure(int lines) => lines * LineHeight + Gap;

    private static int GetWidth(ClipboardEntry entry) => TextWidth - (int)GetIndent(entry);
}
