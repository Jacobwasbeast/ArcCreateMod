using System;
using System.Collections.Generic;
using ArcCreate.Ponder.Elements;
using ArcCreate.Screens.Boards;
using ConsolesForever.Client;
using ConsolesForever.Util.Text;

namespace ArcCreate.Ponder.Drawing;

internal sealed class TextBlock
{
    private readonly List<string> _lines = new();

    internal TextBlock(TextWindow window, int room)
    {
        Room = room;
        WrappedText.Write(L10N.GetString(window.Key), room, _lines);
        foreach (string line in _lines)
            Width = Math.Max(Width, Minecraft.GetInstance().Font.Width(line));
    }

    internal int Room { get; }
    internal int Width { get; }
    internal IReadOnlyList<string> Lines => _lines;
}
