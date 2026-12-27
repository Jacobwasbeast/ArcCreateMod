using System.Collections.Generic;
using Arc.Api.Registries;
using Arc.Api.Util;
using ConsolesForever.Items;

namespace ArcCreate.Processing;

public sealed class ItemRecipes
{
    private readonly DataRegistry<ProcessingRecipe> _registry;
    private volatile ItemRecipeIndex _index;

    internal ItemRecipes(string name)
    {
        _registry = DataRegistry<ProcessingRecipe>.CreateSynced(new Identifier(CreateMod.Id, name),
            ProcessingRecipe.Read);
    }

    public ProcessingRecipe Find(ItemInstance stack)
    {
        if (stack.IsEmpty())
            return null;
        IReadOnlyDictionary<Identifier, ProcessingRecipe> entries = _registry.Entries;
        ItemRecipeIndex index = _index;
        if (index == null || index.Source != entries)
            _index = index = new ItemRecipeIndex(entries);
        return index.Find(stack.GetItem());
    }
}
