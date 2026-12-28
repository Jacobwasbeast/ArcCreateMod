using System.Collections.Generic;
using Arc.Api.Util;
using ArcCreate.Processing;

namespace ArcCreate.Assemblies;

internal sealed class AssemblyIndex
{
    private readonly Dictionary<string, AssemblyPlan> _plans = new();

    internal AssemblyIndex(IReadOnlyDictionary<Identifier, AssemblyRecipe> source)
    {
        Source = source;
        foreach (KeyValuePair<Identifier, AssemblyRecipe> entry in source)
        {
            string id = entry.Key.ToString();
            _plans.Add(id, new AssemblyPlan(id, entry.Value));
        }
    }

    internal IReadOnlyDictionary<Identifier, AssemblyRecipe> Source { get; }

    internal AssemblyPlan Find(string id) => _plans.TryGetValue(id, out AssemblyPlan plan) ? plan : null;

    internal void AddFirstSteps(RecipeBook book, List<ProcessingRecipe> recipes)
    {
        foreach (KeyValuePair<string, AssemblyPlan> entry in _plans)
            if (entry.Value.First.Book == book)
                recipes.Add(entry.Value.First.Recipe);
    }
}
