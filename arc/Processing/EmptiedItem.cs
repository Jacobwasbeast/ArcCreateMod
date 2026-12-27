using Arc.Api.Transfer;
using ConsolesForever.Items;

namespace ArcCreate.Processing;

internal sealed class EmptiedItem
{
    private EmptiedItem(FluidVariant fluid, long amount, ItemInstance rest)
    {
        Fluid = fluid;
        Amount = amount;
        Rest = rest;
    }

    internal FluidVariant Fluid { get; }
    internal long Amount { get; }
    internal ItemInstance Rest { get; }

    internal static EmptiedItem Of(ItemInstance stack)
    {
        if (stack.IsEmpty())
            return null;
        if (ProcessingRecipes.Emptying.Find(stack) is { FluidResults.Count: > 0 } recipe)
        {
            FluidResult fluidResult = recipe.FluidResults[0];
            return new EmptiedItem(fluidResult.Fluid, fluidResult.Amount,
                recipe.Results.Count == 0 ? ItemInstance.Empty : recipe.Results[0].Largest.Copy());
        }

        var container = new ItemContainer(stack);
        (FluidVariant fluid, long amount) = container.Drain();
        return amount == 0 ? null : new EmptiedItem(fluid, amount, container.Item);
    }
}
