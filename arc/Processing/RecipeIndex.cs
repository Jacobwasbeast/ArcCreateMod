using System.Collections.Generic;
using ConsolesForever.Items;

namespace ArcCreate.Processing;

internal sealed class RecipeIndex
{
    private readonly List<ProcessingRecipe> _recipes;
    private readonly Dictionary<Item, List<ProcessingRecipe>> _byItem = new();

    internal RecipeIndex(List<ProcessingRecipe> recipes, object source, object craftingSource, object assemblySource,
        int settings)
    {
        _recipes = recipes;
        WithoutItems = recipes.FindAll(recipe => recipe.Ingredients.Count == 0);
        Source = source;
        CraftingSource = craftingSource;
        AssemblySource = assemblySource;
        Settings = settings;
    }

    internal object Source { get; }
    internal object CraftingSource { get; }
    internal object AssemblySource { get; }
    internal int Settings { get; }
    internal List<ProcessingRecipe> WithoutItems { get; }

    internal List<ProcessingRecipe> StartingWith(Item item)
    {
        lock (_byItem)
        {
            if (_byItem.TryGetValue(item, out List<ProcessingRecipe> found))
                return found;
            found = new List<ProcessingRecipe>();
            foreach (ProcessingRecipe recipe in _recipes)
                if (recipe.Ingredients.Count > 0 && recipe.Ingredients[0].Accepts(item))
                    found.Add(recipe);
            _byItem.Add(item, found);
            return found;
        }
    }
}
