using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Redstone.Detectors;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal sealed class ItemListSource : ListSource
{
    internal ItemListSource() : base("list_items")
    {
    }

    protected override void Collect(DisplayContext context, List<ListEntry> entries)
    {
        if (context.SourceEntity is not SmartObserverBlockEntity observer || observer.FindItems() is not { } items)
            return;
        var amounts = new Dictionary<ItemVariant, long>();
        items.Tally(observer.Filter, amounts);
        foreach (KeyValuePair<ItemVariant, long> amount in amounts)
            entries.Add(new ListEntry(amount.Value, amount.Key.ToStack().GetHoverName()));
    }
}
