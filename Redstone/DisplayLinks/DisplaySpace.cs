namespace ArcCreate.Redstone.DisplayLinks;

internal readonly record struct DisplaySpace(int Rows, int Columns)
{
    internal int GappedColumns { get; init; } = Columns;
    internal int EntriesPerRow { get; init; } = 1;
    internal float BarShare { get; init; } = 1.0f;
    internal int BoardWidth { get; init; }
    internal bool IsBoard => BoardWidth > 0;
}
