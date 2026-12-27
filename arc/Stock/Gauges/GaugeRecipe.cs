using System;
using System.Collections.Generic;
using ArcCreate.Packages.Orders;
using ArcCreate.Processing;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;

namespace ArcCreate.Stock.Gauges;

internal sealed class GaugeRecipe
{
    private const int Size = 3;
    private const int Cells = Size * Size;

    private GaugeRecipe(IReadOnlyList<CountedItem> pattern, int output)
    {
        Pattern = pattern;
        Output = output;
    }

    internal IReadOnlyList<CountedItem> Pattern { get; }
    internal int Output { get; }

    internal static GaugeRecipe Find(ItemInstance made, IReadOnlyList<ItemInstance> inputs)
    {
        if (made.IsEmpty() || inputs.Count == 0)
            return null;
        foreach (Recipe recipe in Recipes.GetInstance().GetRecipes(RecipeCategory.Crafting))
        {
            if (recipe.GetResultItem() is not { } result || result.IsEmpty() || result.GetItem() != made.GetItem() ||
                CraftingConversion.IsManual(recipe) || GetIngredients(recipe) is not { } ingredients)
                continue;
            if (Lay(ingredients, recipe as ShapedRecipe, inputs) is { } pattern)
                return new GaugeRecipe(pattern, result.GetCount());
        }

        return null;
    }

    internal int Count(ItemInstance item)
    {
        int count = 0;
        foreach (CountedItem cell in Pattern)
            if (!cell.Stack.IsEmpty() && cell.Is(item))
                count++;
        return count;
    }

    private static IReadOnlyList<ItemInstance> GetIngredients(Recipe recipe)
    {
        return recipe switch
        {
            ShapedRecipe shaped => shaped.Ingredients,
            ShapelessRecipe shapeless => shapeless.Ingredients,
            _ => null
        };
    }

    private static CountedItem[] Lay(IReadOnlyList<ItemInstance> ingredients, ShapedRecipe shaped,
        IReadOnlyList<ItemInstance> inputs)
    {
        int width = shaped?.Width ?? Math.Min(Size, ingredients.Count);
        int height = shaped?.Height ?? Math.Min(Size, ingredients.Count / Size + 1);
        if (width > Size || height > Size || ingredients.Count > Cells)
            return null;
        var pattern = new CountedItem[Cells];
        for (int i = 0; i < Cells; i++)
            pattern[i] = new CountedItem(ItemInstance.Empty, 1);
        int left = width == 1 ? 1 : 0;
        int top = height == 1 ? 1 : 0;
        var used = new bool[inputs.Count];
        for (int i = 0; i < ingredients.Count; i++)
        {
            if (ingredients[i] == null || ingredients[i].IsEmpty())
                continue;
            int input = FindInput(ingredients[i], inputs);
            if (input < 0)
                return null;
            used[input] = true;
            pattern[(top + i / width) * Size + left + i % width] = new CountedItem(inputs[input], 1);
        }

        return UsesAll(used, inputs) ? pattern : null;
    }

    private static int FindInput(ItemInstance ingredient, IReadOnlyList<ItemInstance> inputs)
    {
        for (int i = 0; i < inputs.Count; i++)
            if (!inputs[i].IsEmpty() && ItemTags.Matches(ingredient, inputs[i]))
                return i;
        return -1;
    }

    private static bool UsesAll(bool[] used, IReadOnlyList<ItemInstance> inputs)
    {
        for (int i = 0; i < used.Length; i++)
        {
            bool isUsed = inputs[i].IsEmpty();
            for (int j = 0; j < used.Length; j++)
                isUsed |= used[j] && inputs[j].GetItem() == inputs[i].GetItem();
            if (!isUsed)
                return false;
        }

        return true;
    }
}
