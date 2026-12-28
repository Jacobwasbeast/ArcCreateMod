using System.Collections.Generic;
using ArcCreate.Logistics.Filters;
using ArcCreate.Processing;
using ArcCreate.Settings.Server;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;

namespace ArcCreate.Saws;

internal static class SawRecipes
{
    internal static List<ProcessingRecipe> Find(ItemInstance stack, ItemFilter filter)
    {
        var found = new List<ProcessingRecipe>();
        foreach (ProcessingRecipe recipe in ProcessingRecipes.Cutting.Matching(stack))
            if (filter.Accepts(recipe.Results[0].Largest))
                found.Add(recipe);
        if (!RecipeSettings.CutsStone.IsOn)
            return found;
        foreach (StonecutterRecipesRecipe recipe in StonecutterRecipes.Recipes)
            if (recipe.Ingredient.Contains(stack.GetItem()) && filter.Accepts(StonecutterRecipes.Assemble(recipe)))
                found.Add(ProcessingRecipe.FromStonecutting(recipe));
        return found;
    }
}
