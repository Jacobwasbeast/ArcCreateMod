using System.Globalization;
using ArcCreate.Redstone.Detectors;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal sealed class ItemCountSource : LineSource
{
    internal ItemCountSource() : base("count_items")
    {
    }

    protected override string ReadLine(DisplayContext context, DisplaySpace space)
    {
        long amount = 0;
        if (context.SourceEntity is SmartObserverBlockEntity observer)
            observer.FindItems()?.Count(observer.Filter, out amount, out _);
        return amount.ToString(CultureInfo.InvariantCulture);
    }

    protected override LineStyle GetStyle(DisplayContext context, string line) => LineStyle.Number;
}
