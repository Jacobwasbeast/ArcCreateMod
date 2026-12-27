using ArcCreate.Decoration.Displays;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal readonly record struct LineStyle(string Key, string Cycle, bool IsWide = false)
{
    internal static LineStyle Text { get; } = new(BoardLayout.PlainKey, BoardStyle.Alphabet);
    internal static LineStyle Number { get; } = new("Number", BoardStyle.Numeric);
    internal static LineStyle Clock { get; } = new("Instant", BoardStyle.Instant);
    internal static LineStyle Bar { get; } = new("Progress", BoardStyle.Instant, true);
}
