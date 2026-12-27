using System;
using System.Collections.Generic;
using Arc.Api.Registries;
using Arc.Api.Util;
using ArcCreate.Assemblies;
using ArcCreate.Settings.Server;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;

namespace ArcCreate.Processing;

public sealed class RecipeBook
{
    private readonly DataRegistry<ProcessingRecipe> _registry;
    private readonly Func<Recipe, ProcessingRecipe> _convert;
    private readonly Func<ProcessingRecipe, string> _describe;
    private readonly Action<List<ProcessingRecipe>> _addMore;
    private volatile RecipeIndex _index;

    internal RecipeBook(string name, Func<Recipe, ProcessingRecipe> convert = null,
        Func<ProcessingRecipe, string> describe = null, Action<List<ProcessingRecipe>> addMore = null)
    {
        Name = name;
        _registry = DataRegistry<ProcessingRecipe>.CreateSynced(new Identifier(CreateMod.Id, name),
            ProcessingRecipe.Read);
        _convert = convert;
        _describe = describe;
        _addMore = addMore;
    }

    internal string Name { get; }

    public ProcessingRecipe Find(ItemInstance stack)
    {
        if (stack.IsEmpty())
            return null;
        IReadOnlyList<ProcessingRecipe> found = Matching(stack);
        return found.Count == 0 ? null : found[0];
    }

    internal string Describe(ProcessingRecipe recipe) => _describe(recipe);

    internal List<ProcessingRecipe> Matching(ItemInstance stack)
    {
        if (AssemblyRecipes.FindPlan(stack)?.NextFor(stack) is { } step && step.Book == this)
            return step.Choices;
        return StartingWith(stack.GetItem());
    }

    internal List<ProcessingRecipe> StartingWith(Item item) => GetIndex().StartingWith(item);

    internal List<ProcessingRecipe> WithoutItems() => GetIndex().WithoutItems;

    private RecipeIndex GetIndex()
    {
        IReadOnlyDictionary<Identifier, ProcessingRecipe> entries = _registry.Entries;
        List<Recipe> crafting = _convert == null
            ? null
            : Recipes.GetInstance().GetRecipes(RecipeCategory.Crafting);
        AssemblyIndex assemblies = AssemblyRecipes.Index;
        RecipeIndex index = _index;
        if (index == null || index.Source != entries || index.CraftingSource != crafting ||
            index.AssemblySource != assemblies || index.Settings != ServerSettings.Revision)
            _index = index = new RecipeIndex(Collect(entries, crafting, assemblies), entries, crafting, assemblies,
                ServerSettings.Revision);
        return index;
    }

    private List<ProcessingRecipe> Collect(IReadOnlyDictionary<Identifier, ProcessingRecipe> entries,
        List<Recipe> crafting, AssemblyIndex assemblies)
    {
        var recipes = new List<ProcessingRecipe>();
        assemblies.AddFirstSteps(this, recipes);
        foreach (KeyValuePair<Identifier, ProcessingRecipe> entry in entries)
            recipes.Add(entry.Value);
        _addMore?.Invoke(recipes);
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
