using System;
using System.Collections.Generic;
using Arc.Api.Recipes;
using ConsolesForever.Items;
using ConsolesForever.Packs;
using ConsolesForever.Util.Io;

namespace ArcCreate.Processing;

public sealed class ProcessingRecipe
{
    private ProcessingRecipe(List<List<Item>> ingredients, List<ProcessingResult> results, int duration)
    {
        Ingredients = ingredients;
        Results = results;
        Duration = duration;
    }

    public IReadOnlyList<List<Item>> Ingredients { get; }
    public IReadOnlyList<ProcessingResult> Results { get; }
    public int Duration { get; }

    internal static ProcessingRecipe Read(JsonValue json)
    {
        var ingredients = new List<List<Item>>();
        foreach (JsonValue ingredient in ReadList(json, "ingredients"))
            ingredients.Add(IngredientRegistry.Resolve(ingredient));
        var results = new List<ProcessingResult>();
        foreach (JsonValue result in ReadList(json, "results"))
            results.Add(ProcessingResult.Read(result));
        return new ProcessingRecipe(ingredients, results, (int)JavaData.JsonNumber(json, "processing_time", 0.0));
    }

    private static List<JsonValue> ReadList(JsonValue json, string name)
    {
        JsonValue list = JavaData.JsonMember(json, name);
        if (list == null || list.Type != JsonValueType.Array || list.Items.Count == 0)
            throw new FormatException("Expected a list of " + name);
        return list.Items;
    }
}
