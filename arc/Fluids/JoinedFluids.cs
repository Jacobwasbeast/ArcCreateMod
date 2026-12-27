using System.Collections.Generic;
using Arc.Api.Transfer;

namespace ArcCreate.Fluids;

internal sealed class JoinedFluids : IStorage<FluidVariant>
{
    private readonly IReadOnlyList<IStorage<FluidVariant>> _parts;
    private readonly List<IStorageView<FluidVariant>> _views = new();

    internal JoinedFluids(IReadOnlyList<IStorage<FluidVariant>> parts)
    {
        _parts = parts;
    }

    public long Insert(FluidVariant resource, long maxAmount, Transaction transaction)
    {
        long left = maxAmount;
        for (int i = 0; i < _parts.Count && left > 0; i++)
            if (Holds(_parts[i], resource, transaction))
                left -= _parts[i].Insert(resource, left, transaction);
        for (int i = 0; i < _parts.Count && left > 0; i++)
            left -= _parts[i].Insert(resource, left, transaction);
        return maxAmount - left;
    }

    public long Extract(FluidVariant resource, long maxAmount, Transaction transaction)
    {
        long left = maxAmount;
        for (int i = 0; i < _parts.Count && left > 0; i++)
            left -= _parts[i].Extract(resource, left, transaction);
        return maxAmount - left;
    }

    public void GetViews(Transaction transaction, List<IStorageView<FluidVariant>> views)
    {
        for (int i = 0; i < _parts.Count; i++)
            _parts[i].GetViews(transaction, views);
    }

    private bool Holds(IStorage<FluidVariant> part, FluidVariant resource, Transaction transaction)
    {
        _views.Clear();
        part.GetViews(transaction, _views);
        foreach (IStorageView<FluidVariant> view in _views)
            if (view.Amount > 0 && view.Resource.Equals(resource))
                return true;
        return false;
    }
}
