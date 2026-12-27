using System.Collections.Generic;
using Arc.Api.Transfer;
using ConsolesForever.Items;

namespace ArcCreate.Logistics.Filters;

internal sealed class ListTest : FilterTest
{
    private readonly List<FilterTest> _entries = new();
    private readonly bool _denies;
    private readonly bool _respectsData;

    internal ListTest(ListFilter filter)
    {
        _denies = filter.Denies;
        _respectsData = filter.RespectsData;
        foreach (ItemInstance entry in filter.FindEntries())
            _entries.Add(Of(entry));
    }

    internal override bool Accepts(ItemInstance stack, bool matchesData)
    {
        foreach (FilterTest entry in _entries)
            if (entry.Accepts(stack, _respectsData))
                return !_denies;
        return _denies;
    }

    internal override bool Accepts(FluidVariant fluid, bool matchesData)
    {
        foreach (FilterTest entry in _entries)
            if (entry.Accepts(fluid, _respectsData))
                return !_denies;
        return _denies;
    }
}
