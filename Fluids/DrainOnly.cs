using System.Collections.Generic;
using Arc.Api.Transfer;

namespace ArcCreate.Fluids;

internal sealed class DrainOnly : IStorage<FluidVariant>
{
    private readonly IStorage<FluidVariant> _source;

    internal DrainOnly(IStorage<FluidVariant> source)
    {
        _source = source;
    }

    public long Insert(FluidVariant resource, long maxAmount, Transaction transaction) => 0;

    public long Extract(FluidVariant resource, long maxAmount, Transaction transaction)
    {
        return _source.Extract(resource, maxAmount, transaction);
    }

    public void GetViews(Transaction transaction, List<IStorageView<FluidVariant>> views)
    {
        _source.GetViews(transaction, views);
    }
}
