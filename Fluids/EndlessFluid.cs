using System.Collections.Generic;
using Arc.Api.Transfer;

namespace ArcCreate.Fluids;

internal sealed class EndlessFluid : IStorage<FluidVariant>, IStorageView<FluidVariant>
{
    private readonly FluidCell _cell;

    internal EndlessFluid(FluidCell cell)
    {
        _cell = cell;
    }

    public FluidVariant Resource => _cell.Resource;
    public long Amount => _cell.Amount;
    public long Capacity => _cell.Capacity;

    public long Insert(FluidVariant resource, long maxAmount, Transaction transaction) => maxAmount;

    public long Extract(FluidVariant resource, long maxAmount, Transaction transaction)
    {
        return !_cell.IsEmpty && Resource.Equals(resource) ? maxAmount : 0;
    }

    public void GetViews(Transaction transaction, List<IStorageView<FluidVariant>> views)
    {
        if (!_cell.IsEmpty)
            views.Add(this);
    }
}
