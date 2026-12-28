using System.Collections.Generic;
using Arc.Api.Registries;
using Arc.Api.Util;
using ConsolesForever.Items;

namespace ArcCreate.Assemblies;

internal static class AssemblyRecipes
{
    private static DataRegistry<AssemblyRecipe> s_registry;
    private static volatile AssemblyIndex s_index;

    internal static AssemblyIndex Index
    {
        get
        {
            IReadOnlyDictionary<Identifier, AssemblyRecipe> entries = s_registry.Entries;
            AssemblyIndex index = s_index;
            if (index == null || index.Source != entries)
                s_index = index = new AssemblyIndex(entries);
            return index;
        }
    }

    internal static void Register()
    {
        s_registry = DataRegistry<AssemblyRecipe>.CreateSynced(new Identifier(CreateMod.Id, "sequenced_assembly"),
            AssemblyRecipe.Read);
    }

    internal static AssemblyPlan FindPlan(ItemInstance stack)
    {
        return AssemblyPlan.GetPlanId(stack) is { } id ? Index.Find(id) : null;
    }
}
