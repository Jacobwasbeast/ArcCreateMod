using System.Collections.Generic;
using ArcCreate.Packages.Orders;
using ArcCreate.Stock.Links;
using ArcCreate.Stock.Networks;
using ConsolesForever.Core;

namespace ArcCreate.Packages.Packagers;

internal sealed class PackagerFixtures
{
    private readonly PackagerBlockEntity _packager;
    private readonly List<PromiseQueue> _promises = new();

    internal PackagerFixtures(PackagerBlockEntity packager)
    {
        _packager = packager;
    }

    internal StockLinkBlockEntity FindLink()
    {
        foreach (Direction side in Direction.Values)
            if (FindOn(side) is StockLinkBlockEntity link)
                return link;
        return null;
    }

    internal bool HasPromises()
    {
        CollectPromises();
        return _promises.Count > 0;
    }

    internal void Announce(ItemSummary before, ItemSummary after)
    {
        if (!HasPromises())
            return;
        foreach (CountedItem item in after.All)
        {
            int arrived = item.Count - before.CountOf(item.Stack);
            if (arrived <= 0)
                continue;
            foreach (PromiseQueue queue in _promises)
                queue.OnArrived(item.Stack, arrived);
        }
    }

    private void CollectPromises()
    {
        _promises.Clear();
        foreach (Direction side in Direction.Values)
            FindOn(side)?.CollectPromises(_promises);
    }

    private IPackagerFixture FindOn(Direction side)
    {
        BlockPos pos = _packager.Pos.Relative(side);
        return _packager.Level.HasChunkAt(pos) &&
               _packager.Level.GetBlockEntity(pos) is IPackagerFixture fixture && fixture.IsOn(_packager.Pos)
            ? fixture
            : null;
    }
}
