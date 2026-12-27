using System.Collections.Generic;
using Arc.Api.Util;
using ConsolesForever.Items;

namespace ArcCreate.Processing;

internal sealed class ItemRecipeIndex
{
    private readonly Dictionary<Item, ProcessingRecipe> _recipes = new();

    internal ItemRecipeIndex(IReadOnlyDictionary<Identifier, ProcessingRecipe> source)
    {
        Source = source;
        foreach (KeyValuePair<Identifier, ProcessingRecipe> entry in source)
            foreach (Item item in entry.Value.Ingredients[0])
                _recipes.TryAdd(item, entry.Value);
    }

    internal IReadOnlyDictionary<Identifier, ProcessingRecipe> Source { get; }

    internal ProcessingRecipe Find(Item item) => _recipes.GetValueOrDefault(item);
}
