using ArcCreate.Decoration.Displays;

namespace ArcCreate.Redstone.DisplayLinks;

internal sealed class DisplayRow
{
    internal DisplayRow(BoardLayout layout, params string[] texts)
    {
        Layout = layout;
        Texts = texts;
    }

    internal BoardLayout Layout { get; }
    internal string[] Texts { get; }
    internal string Text => string.Concat(Texts);
}
