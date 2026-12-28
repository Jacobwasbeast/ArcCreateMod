using System.Collections.Generic;
using ArcCreate.Settings.Server;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;

namespace ArcCreate.Processing;

internal static class CraftingConversion
{
    private const string ManualOnly = "_manual_only";
    private const int SmallSquare = 4;
    private const int LargeSquare = 9;

    internal static ProcessingRecipe ToMixing(Recipe recipe)
    {
        if (!RecipeSettings.MixesShapeless.IsOn || recipe is not ShapelessRecipe shapeless ||
            shapeless.Ingredients.Count < 2 || IsManual(recipe) || IsSquare(shapeless.Ingredients))
            return null;
        return ProcessingRecipe.FromCrafting(shapeless.Ingredients, shapeless.ResultItem);
    }

    internal static ProcessingRecipe ToCompacting(Recipe recipe)
    {
        IReadOnlyList<ItemInstance> ingredients = recipe switch
        {
            ShapedRecipe { KeepTag: false } shaped => shaped.Ingredients,
            ShapelessRecipe shapeless => shapeless.Ingredients,
            _ => null
        };
        if (!RecipeSettings.PressesSquares.IsOn || ingredients == null || IsManual(recipe) || !IsSquare(ingredients))
            return null;
        return ProcessingRecipe.FromCrafting(ingredients, recipe.GetResultItem());
    }

    internal static bool IsManual(Recipe recipe) => recipe.Id != null && recipe.Id.EndsWith(ManualOnly);

    private static bool IsSquare(IReadOnlyList<ItemInstance> ingredients)
    {
        if (ingredients.Count != SmallSquare && ingredients.Count != LargeSquare)
            return false;
        ItemInstance first = ingredients[0];
        if (first == null || first.IsEmpty())
            return false;
        for (int i = 1; i < ingredients.Count; i++)
        {
            ItemInstance other = ingredients[i];
            if (other == null || other.IsEmpty() || other.GetItem() != first.GetItem() ||
                other.AuxValue != first.AuxValue)
                return false;
        }

        return true;
    }
}
