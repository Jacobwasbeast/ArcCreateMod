using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Trains.Running;

namespace ArcCreate.Trains.Schedules.Conditions;

internal sealed class FluidCargoCondition : CargoCondition
{
    internal FluidCargoCondition() : base("fluid_threshold")
    {
    }

    protected override string UnitKey => ThresholdKeys + "buckets";

    protected override long Count(Train train)
    {
        long amount = 0;
        var views = new List<IStorageView<FluidVariant>>();
        using Transaction transaction = Transaction.OpenOuter();
        foreach (Carriage carriage in train.Carriages)
        {
            views.Clear();
            carriage.Contraption.Storage.Fluids.GetViews(transaction, views);
            foreach (IStorageView<FluidVariant> view in views)
                if (!view.Resource.IsBlank && Filter.Accepts(view.Resource))
                    amount += view.Amount;
        }

        return amount / FluidConstants.Bucket;
    }
}
