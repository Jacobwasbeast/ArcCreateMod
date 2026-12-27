using System;
using System.Collections.Generic;
using Arc.Api.Registries;
using Arc.Api.Util;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;

namespace ArcCreate.Processing;

public sealed class RecipeBook
{
    private readonly DataRegistry<ProcessingRecipe> _registry;
    private readonly Func<Recipe, ProcessingRecipe> _convert;
    private volatile RecipeIndex _index;

    internal RecipeBook(string name, Func<Recipe, ProcessingRecipe> convert = null)
    {
        _registry = DataRegistry<ProcessingRecipe>.CreateSynced(new Identifier(CreateMod.Id, name),
            ProcessingRecipe.Read);
        _convert = convert;
    }

    public ProcessingRecipe Find(ItemInstance stack)
    {
        if (stack.IsEmpty())
            return null;
        IReadOnlyList<ProcessingRecipe> found = StartingWith(stack.GetItem());
        return found.Count == 0 ? null : found[0];
    }

    internal List<ProcessingRecipe> StartingWith(Item item) => GetIndex().StartingWith(item);

    internal List<ProcessingRecipe> WithoutItems() => GetIndex().WithoutItems;

    private RecipeIndex GetIndex()
    {
        IReadOnlyDictionary<Identifier, ProcessingRecipe> entries = _registry.Entries;
        List<Recipe> crafting = _convert == null
            ? null
            : Recipes.GetInstance().GetRecipes(RecipeCategory.Crafting);
        RecipeIndex index = _index;
        if (index == null || index.Source != entries || index.CraftingSource != crafting)
            _index = index = new RecipeIndex(Collect(entries, crafting), entries, crafting);
        return index;
    }

    private List<ProcessingRecipe> Collect(IReadOnlyDictionary<Identifier, ProcessingRecipe> entries,
        List<Recipe> crafting)
    {
        var recipes = new List<ProcessingRecipe>();
        foreach (KeyValuePair<Identifier, ProcessingRecipe> entry in entries)
            recipes.Add(entry.Value);
        if (crafting == null)
            return recipes;
        foreach (Recipe recipe in crafting)
        {
            ProcessingRecipe converted = _convert(recipe);
            if (converted != null)
                recipes.Add(converted);
        }

        return recipes;
    }
}
