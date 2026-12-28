using System;
using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Contraptions.Storage;
using ArcCreate.Trains.Running;

namespace ArcCreate.Trains.Schedules;

internal sealed class CargoWatch
{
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

    internal static int Measure(Train train)
    {
        var state = new HashCode();
        var views = new List<IStorageView<FluidVariant>>();
        using Transaction transaction = Transaction.OpenOuter();
        foreach (Carriage carriage in train.Carriages)
        {
            MovedStorage storage = carriage.Contraption.Storage;
            state.Add(storage.ItemVersion);
            views.Clear();
            storage.Fluids.GetViews(transaction, views);
            foreach (IStorageView<FluidVariant> view in views)
                state.Add(view.Amount);
        }

        return state.ToHashCode();
    }
}
