using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Schedules.Settings;
using ConsolesForever.Items;

namespace ArcCreate.Trains.Schedules.Conditions;

internal sealed class ItemCargoCondition : CargoCondition
{
    private readonly ChoiceSetting _unit;

    internal ItemCargoCondition()
        : this(new ChoiceSetting("Measure", ThresholdKeys + "item_measure", 0, ThresholdKeys + "items",
            ThresholdKeys + "stacks"))
    {
    }

    private ItemCargoCondition(ChoiceSetting unit) : base("item_threshold", unit)
    {
        _unit = unit;
    }

    protected override string UnitKey => _unit.Key;

    protected override long Count(Train train)
    {
        bool countsStacks = _unit.Index != 0;
        long count = 0;
        var views = new List<IStorageView<ItemVariant>>();
        using Transaction transaction = Transaction.OpenOuter();
        foreach (Carriage carriage in train.Carriages)
        {
            views.Clear();
            carriage.Contraption.Storage.AllItems.GetViews(transaction, views);
            foreach (IStorageView<ItemVariant> view in views)
            {
                if (view.Resource.IsBlank || view.Amount <= 0)
                    continue;
                ItemInstance stack = view.Resource.ToStack();
                if (Filter.Accepts(stack))
                    count += countsStacks ? view.Amount / stack.GetMaxStackSize() : view.Amount;
            }
        }

        return count;
    }
}
