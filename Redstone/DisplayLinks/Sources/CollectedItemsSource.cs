using System.Globalization;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal sealed class CollectedItemsSource : LineSource, IItemCounter
{
    private const string CollectedTag = "Collected";
    private const int SlowRefreshTicks = 200;

    internal CollectedItemsSource() : base("accumulate_items")
    {
    }

    internal override int RefreshTicks => SlowRefreshTicks;

    public void OnItemsPassed(DisplayContext context, int count)
    {
        context.Config.PutInt(CollectedTag, context.Config.GetInt(CollectedTag) + count);
    }

    internal override void OnSignalReset(DisplayContext context) => context.Config.Remove(CollectedTag);

    protected override string ReadLine(DisplayContext context, DisplaySpace space)
    {
        return context.Config.GetInt(CollectedTag).ToString(CultureInfo.InvariantCulture);
    }

    protected override LineStyle GetStyle(DisplayContext context, string line) => LineStyle.Number;
}
