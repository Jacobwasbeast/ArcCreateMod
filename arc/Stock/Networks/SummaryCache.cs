using System.Collections.Generic;
using ArcCreate.Packages.Orders;

namespace ArcCreate.Stock.Networks;

internal sealed class SummaryCache
{
    private readonly Dictionary<long, (ItemSummary Summary, int Until)> _summaries = new();
    private readonly int _lifetime;

    internal SummaryCache(int lifetime)
    {
        _lifetime = lifetime;
    }

    internal ItemSummary Find(long network, int now)
    {
        return _summaries.TryGetValue(network, out (ItemSummary Summary, int Until) known) && known.Until > now
            ? known.Summary
            : null;
    }

    internal ItemSummary Keep(long network, ItemSummary summary, int now)
    {
        _summaries[network] = (summary, now + _lifetime);
        return summary;
    }

    internal void Forget(long network) => _summaries.Remove(network);

    internal void Clear() => _summaries.Clear();
}
