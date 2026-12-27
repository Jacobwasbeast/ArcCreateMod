using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Fluids;
using ConsolesForever.Blocks;

namespace ArcCreate.Steam;

internal sealed class BoilerSupply : SnapshotParticipant<long>, IStorage<FluidVariant>
{
    private long _gathered;

    public long Insert(FluidVariant resource, long maxAmount, Transaction transaction)
    {
        if (resource.Fluid != Blocks.Water)
            return 0;
        UpdateSnapshots(transaction);
        _gathered += maxAmount;
        return maxAmount;
    }

    public long Extract(FluidVariant resource, long maxAmount, Transaction transaction) => 0;

    public void GetViews(Transaction transaction, List<IStorageView<FluidVariant>> views)
    {
    }

    internal float Take()
    {
        float taken = (float)_gathered / FluidUnits.Smallest;
        _gathered = 0;
        return taken;
    }

    protected override long CreateSnapshot() => _gathered;

    protected override void ReadSnapshot(long snapshot) => _gathered = snapshot;
}
