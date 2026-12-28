namespace ArcCreate.Decoration.Displays;

internal sealed class BoardLayout
{
    internal const string PlainKey = "Default";

    internal BoardLayout(string key, params BoardStyle[] styles)
    {
        Key = key;
        Styles = styles;
    }

    internal string Key { get; }
    internal BoardStyle[] Styles { get; }

    internal static BoardLayout Plain(int letters)
    {
        return new BoardLayout(PlainKey, new BoardStyle(BoardStyle.Alphabet, letters));
    }
}
