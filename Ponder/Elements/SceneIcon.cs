namespace ArcCreate.Ponder.Elements;

internal sealed record SceneIcon(int Column, int Row)
{
    internal static SceneIcon Add { get; } = new(0, 0);
    internal static SceneIcon Grid { get; } = new(2, 0);
    internal static SceneIcon Split { get; } = new(4, 3);
    internal static SceneIcon ForcedSplit { get; } = new(5, 3);
    internal static SceneIcon RoundRobin { get; } = new(6, 3);
    internal static SceneIcon ForcedRoundRobin { get; } = new(7, 3);
    internal static SceneIcon PreferNearest { get; } = new(8, 3);
    internal static SceneIcon Randomize { get; } = new(9, 3);
    internal static SceneIcon Synchronize { get; } = new(10, 3);
    internal static SceneIcon Pave { get; } = new(9, 4);
    internal static SceneIcon Fill { get; } = new(10, 4);
    internal static SceneIcon WideFill { get; } = new(11, 4);
    internal static SceneIcon Close { get; } = new(1, 9);
}
