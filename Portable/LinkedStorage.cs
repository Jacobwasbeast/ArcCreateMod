using System.Collections.Generic;
using Arc.Api.Transfer;

namespace ArcCreate.Portable;

internal class LinkedStorage<T> : SnapshotParticipant<bool>, IStorage<T> where T : class, ITransferVariant
{
    private readonly InterfaceBlockEntity _interface;

    internal LinkedStorage(InterfaceBlockEntity portable)
    {
        _interface = portable;
    }

    internal IStorage<T> Source { get; set; }

    public long Insert(T resource, long maxAmount, Transaction transaction)
    {
        return CanTransfer() ? Note(Source.Insert(resource, maxAmount, transaction), transaction) : 0;
    }

    public long Extract(T resource, long maxAmount, Transaction transaction)
    {
        return CanTransfer() ? Note(Source.Extract(resource, maxAmount, transaction), transaction) : 0;
    }

    public void GetViews(Transaction transaction, List<IStorageView<T>> views)
    {
        if (CanTransfer())
            Source.GetViews(transaction, views);
    }

    protected bool CanTransfer() => Source != null && _interface.CanTransfer();

    protected override bool CreateSnapshot() => true;

    protected override void ReadSnapshot(bool snapshot)
    {
    }

    protected override void OnFinalCommit() => _interface.OnTransferred();

    private long Note(long moved, Transaction transaction)
    {
        if (moved > 0)
            UpdateSnapshots(transaction);
        return moved;
    }
}
