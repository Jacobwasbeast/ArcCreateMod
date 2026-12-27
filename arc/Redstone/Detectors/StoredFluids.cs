using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Fluids;
using ArcCreate.Logistics.Filters;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Redstone.Detectors;

internal sealed class StoredFluids
{
    private readonly List<IStorageView<FluidVariant>> _views = new();
    private IStorage<FluidVariant> _storage;

    internal bool Exist => _storage != null;

    internal static bool ExistAt(Level level, BlockPos pos) => FluidStorage.Sided.Find(level, pos, null) != null;

    internal void Find(Level level, BlockPos pos)
    {
        _storage = level.HasChunkAt(pos) ? FluidStorage.Sided.Find(level, pos, null) : null;
    }

    internal bool Hold(ItemFilter filter)
    {
        using Transaction transaction = Transaction.OpenOuter();
        CollectViews(transaction);
        foreach (IStorageView<FluidVariant> view in _views)
            if (!view.Resource.IsBlank && view.Amount > 0 && filter.Accepts(view.Resource))
                return true;
        return false;
    }

    internal void Count(ItemFilter filter, out long amount, out long room)
    {
        amount = 0;
        room = 0;
        using Transaction transaction = Transaction.OpenOuter();
        CollectViews(transaction);
        foreach (IStorageView<FluidVariant> view in _views)
        {
            room += view.Capacity / FluidUnits.Smallest;
            if (!view.Resource.IsBlank && filter.Accepts(view.Resource))
                amount += view.Amount / FluidUnits.Smallest;
        }
    }

    internal void Tally(ItemFilter filter, Dictionary<FluidVariant, long> amounts)
    {
        using Transaction transaction = Transaction.OpenOuter();
        CollectViews(transaction);
        foreach (IStorageView<FluidVariant> view in _views)
            if (!view.Resource.IsBlank && view.Amount > 0 && filter.Accepts(view.Resource))
                amounts[view.Resource] = amounts.GetValueOrDefault(view.Resource) +
                                         view.Amount / FluidUnits.Smallest;
    }

    private void CollectViews(Transaction transaction)
    {
        _views.Clear();
        _storage.GetViews(transaction, _views);
    }
}
