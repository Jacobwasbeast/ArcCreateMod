using System.Collections.Generic;
using Arc.Api.Transfer;
using ConsolesForever.Items;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Processing;

internal static class ItemFilling
{
    internal static bool CanFill(ItemInstance stack)
    {
        return !stack.IsEmpty() && (ProcessingRecipes.Filling.StartingWith(stack.GetItem()).Count > 0 ||
                                    new ItemContainer(stack).HasRoom());
    }

    internal static long GetAmount(ItemInstance stack, FluidVariant fluid)
    {
        return FindRecipe(stack, fluid)?.Fluids[0].Amount ?? new ItemContainer(stack).Fill(fluid);
    }

    internal static void Fill(ItemInstance stack, FluidVariant fluid, Random random, List<ItemInstance> results)
    {
        if (FindRecipe(stack, fluid) is { } recipe)
        {
            recipe.Apply(1, random, results);
        }
        else
        {
            var container = new ItemContainer(stack);
            container.Fill(fluid);
            results.Add(container.Item);
        }

        stack.Shrink(1);
    }

    private static ProcessingRecipe FindRecipe(ItemInstance stack, FluidVariant fluid)
    {
        foreach (ProcessingRecipe recipe in ProcessingRecipes.Filling.StartingWith(stack.GetItem()))
            if (recipe.Fluids.Count > 0 && recipe.Fluids[0].Matches(fluid))
                return recipe;
        return null;
    }
}
