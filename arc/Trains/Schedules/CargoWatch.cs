using System;
using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Contraptions.Storage;
using ArcCreate.Trains.Running;

namespace ArcCreate.Trains.Schedules;

internal sealed class CargoWatch
{
    private readonly List<IStorageView<FluidVariant>> _views = new();

    internal int State { get; private set; }
    internal int IdleTicks { get; private set; }

    internal void Start(Train train)
    {
        State = Measure(train);
        IdleTicks = 0;
    }

    internal void Tick(Train train)
    {
        int state = Measure(train);
        IdleTicks = state == State ? IdleTicks + 1 : 0;
        State = state;
    }

    private int Measure(Train train)
    {
        var state = new HashCode();
        using Transaction transaction = Transaction.OpenOuter();
        foreach (Carriage carriage in train.Carriages)
        {
            MovedStorage storage = carriage.Contraption.Storage;
            state.Add(storage.ItemVersion);
            _views.Clear();
            storage.Fluids.GetViews(transaction, _views);
            foreach (IStorageView<FluidVariant> view in _views)
                state.Add(view.Amount);
        }

        return state.ToHashCode();
    }
}
