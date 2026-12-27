using System.Collections.Generic;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Equipment.Blueprints;

internal static class BlueprintTable
{
    private const int Size = 3;

    internal static CraftingContainer Make() => new(null, Size, Size);

    internal static Recipe FindRecipe(CraftingContainer table, Level level)
    {
        List<Recipe> recipes = Recipes.GetInstance().GetRecipes(RecipeCategory.Crafting);
        foreach (Recipe recipe in recipes)
            if (recipe.Matches(table, level))
                return recipe;
        return null;
    }
}
