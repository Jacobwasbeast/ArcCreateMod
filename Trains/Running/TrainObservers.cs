using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Logistics;
using ArcCreate.Logistics.Filters;
using ArcCreate.Trains.Observers;
using ArcCreate.Trains.Schedules;

namespace ArcCreate.Trains.Running;

internal sealed class TrainObservers
{
    private readonly Train _train;
    private readonly List<PassedObserver> _passed = new();
    private readonly List<IStorageView<FluidVariant>> _fluids = new();

    internal TrainObservers(Train train)
    {
        _train = train;
    }

    internal void Meet(ObserverPoint observer)
    {
        if (Find(observer.Id) < 0)
            _passed.Add(new PassedObserver(observer.Id, null, false));
    }

    internal void Leave(ObserverPoint observer)
    {
        int index = Find(observer.Id);
        if (index >= 0)
            _passed.RemoveAt(index);
    }

    internal void Forget() => _passed.Clear();

    internal void Tick()
    {
        if (_passed.Count == 0)
            return;
        int? version = null;
        for (int i = 0; i < _passed.Count; i++)
        {
            PassedObserver passed = _passed[i];
            if (_train.Graph.FindPoint(passed.Id) is not ObserverPoint observer)
                continue;
            if (!observer.Filter.Item.IsEmpty())
            {
                version ??= CargoWatch.Measure(_train);
                if (passed.Version != version)
                    _passed[i] = passed = new PassedObserver(passed.Id, version, Carries(observer.Filter));
                if (!passed.IsWanted)
                    continue;
            }

            observer.Notice(_train);
        }
    }

    private int Find(long id)
    {
        for (int i = 0; i < _passed.Count; i++)
            if (_passed[i].Id == id)
                return i;
        return -1;
    }

    private bool Carries(ItemFilter filter)
    {
        foreach (Carriage carriage in _train.Carriages)
            if (HoldsItem(carriage, filter) || HoldsFluid(carriage, filter))
                return true;
        return false;
    }

    private static bool HoldsItem(Carriage carriage, ItemFilter filter)
    {
        foreach (CountedInventory inventory in carriage.Contraption.Storage.Inventories)
            for (uint slot = 0; slot < inventory.Size; slot++)
                if (!inventory.GetItem(slot).IsEmpty() && filter.Accepts(inventory.GetItem(slot)))
                    return true;
        return false;
    }

    private bool HoldsFluid(Carriage carriage, ItemFilter filter)
    {
        _fluids.Clear();
        using Transaction transaction = Transaction.OpenOuter();
        carriage.Contraption.Storage.Fluids.GetViews(transaction, _fluids);
        foreach (IStorageView<FluidVariant> view in _fluids)
            if (view.Amount > 0 && filter.Accepts(view.Resource))
                return true;
        return false;
    }

    private readonly record struct PassedObserver(long Id, int? Version, bool IsWanted);
}
