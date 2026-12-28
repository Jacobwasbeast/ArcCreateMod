namespace ArcCreate.Decoration.Displays;

internal readonly record struct BoardStyle(string Cycle, int Letters)
{
    internal const string Alphabet = " ABCDEFGHIJKLMNOPQRSTUVXYZ";
    internal const string Numeric = " 0123456789";
    internal const string Instant = " ";

    internal bool HasGap { get; init; }
    internal bool IsRightAligned { get; init; }
    internal bool IsWide { get; init; }
    internal bool IsWhole { get; init; }
}
