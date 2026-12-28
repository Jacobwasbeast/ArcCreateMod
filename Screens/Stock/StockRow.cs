namespace ArcCreate.Screens.Stock;

internal readonly record struct StockRow(StockGroup Group, int First)
{
    internal const int Heading = -1;

    internal bool IsHeading => First == Heading;
}
