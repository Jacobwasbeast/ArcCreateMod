using System;
using System.Collections.Generic;
using Arc.Api.Recipes;
using ArcCreate.Burners;
using ConsolesForever.Items;
using ConsolesForever.Packs;
using ConsolesForever.Util.Io;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Processing;

public sealed class ProcessingRecipe
{
    private const string Unheated = "none";
    private const string Heated = "heated";
    private const string Superheated = "superheated";

    private ProcessingRecipe(List<ItemIngredient> ingredients, List<ProcessingResult> results, int duration,
        HeatLevel heat)
    {
        Ingredients = ingredients;
        Results = results;
        Duration = duration;
        MinimumHeat = heat;
    }

    public IReadOnlyList<ItemIngredient> Ingredients { get; }
    public IReadOnlyList<ProcessingResult> Results { get; }
    public int Duration { get; }
    public HeatLevel MinimumHeat { get; }

    internal static ProcessingRecipe Read(JsonValue json)
    {
        var ingredients = new List<ItemIngredient>();
        foreach (JsonValue ingredient in ReadList(json, "ingredients"))
            ingredients.Add(new ItemIngredient(IngredientRegistry.Resolve(ingredient)));
        var results = new List<ProcessingResult>();
        foreach (JsonValue result in ReadList(json, "results"))
            results.Add(ProcessingResult.Read(result));
        return new ProcessingRecipe(ingredients, results, (int)JavaData.JsonNumber(json, "processing_time", 0.0),
            ReadHeat(JavaData.JsonString(json, "heat_requirement", Unheated)));
    }

    internal static ProcessingRecipe FromCrafting(IReadOnlyList<ItemInstance> crafting, ItemInstance result)
    {
        var ingredients = new List<ItemIngredient>(crafting.Count);
        foreach (ItemInstance ingredient in crafting)
            ingredients.Add(new ItemIngredient(ingredient));
        return new ProcessingRecipe(ingredients, new List<ProcessingResult> { new(result, 1.0f) }, 0,
            HeatLevel.None);
    }

    internal void Apply(int times, Random random, List<ItemInstance> results)
    {
        for (int i = 0; i < times; i++)
            foreach (ProcessingResult result in Results)
                Gather(results, result.Roll(random));
    }

    private static void Gather(List<ItemInstance> results, ItemInstance made)
    {
        foreach (ItemInstance stack in results)
        {
            if (made.IsEmpty())
                return;
            if (stack.GetItem() != made.GetItem())
                continue;
            int moved = Math.Min(made.GetCount(), stack.GetMaxStackSize() - stack.GetCount());
            stack.Grow(moved);
            made.Shrink(moved);
        }

        if (!made.IsEmpty())
            results.Add(made);
    }

    private static HeatLevel ReadHeat(string name)
    {
        return name switch
        {
            Unheated => HeatLevel.None,
            Heated => HeatLevel.Fading,
            Superheated => HeatLevel.Seething,
            _ => throw new FormatException("Unknown heat requirement " + name)
        };
    }

    private static List<JsonValue> ReadList(JsonValue json, string name)
    {
        JsonValue list = JavaData.JsonMember(json, name);
        if (list == null || list.Type != JsonValueType.Array || list.Items.Count == 0)
            throw new FormatException("Expected a list of " + name);
        return list.Items;
    }
}
