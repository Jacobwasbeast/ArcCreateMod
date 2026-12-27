using System.Collections.Generic;
using ArcCreate.Processing;
using ArcCreate.Sandpaper;
using ConsolesForever.Items;

namespace ArcCreate.Deployers;

internal static class DeployerRecipes
{
    internal static ProcessingRecipe Find(ItemInstance stack, ItemInstance held)
    {
        if (held.GetItem() is SandpaperItem && ProcessingRecipes.Polishing.Find(stack) is { } polishing)
            return polishing;
        return Find(ProcessingRecipes.Deploying, stack, held) ?? Find(ProcessingRecipes.ItemApplication, stack, held);
    }

    internal static ProcessingRecipe Find(RecipeBook book, ItemInstance stack, ItemInstance held)
    {
        if (stack.IsEmpty())
            return null;
        List<ProcessingRecipe> recipes = book.StartingWith(stack.GetItem());
        foreach (ProcessingRecipe recipe in recipes)
            if (recipe.Ingredients[1].Matches(held))
                return recipe;
        return null;
    }
}
