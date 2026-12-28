using System;
using System.Collections.Generic;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;

namespace ArcCreate.Fans.Treatments;

internal static class Cooking
{
    internal static ItemInstance Find(FurnaceRecipesType type, ItemInstance stack)
    {
        return FurnaceRecipes.GetInstance(type).GetResult(stack);
    }

    internal static void Cook(ItemInstance result, int count, List<ItemInstance> results)
    {
        for (int left = result.GetCount() * count; left > 0; left -= result.GetMaxStackSize())
        {
            ItemInstance made = result.Copy();
            made.SetCount(Math.Min(left, result.GetMaxStackSize()));
            results.Add(made);
        }
    }
}
