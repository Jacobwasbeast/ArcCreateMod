using System;
using System.Collections.Generic;
using Arc.Api.Recipes;
using ConsolesForever.Items;
using ConsolesForever.Packs;
using ConsolesForever.Util.Io;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Processing;

public sealed class ProcessingRecipe
{
    private const string Unheated = "none";

    private ProcessingRecipe(List<ItemIngredient> ingredients, List<ProcessingResult> results, int duration)
    {
        Ingredients = ingredients;
        Results = results;
        Duration = duration;
    }

    public IReadOnlyList<ItemIngredient> Ingredients { get; }
    public IReadOnlyList<ProcessingResult> Results { get; }
    public int Duration { get; }

    internal static ProcessingRecipe Read(JsonValue json)
    {
        if (JavaData.JsonString(json, "heat_requirement", Unheated) != Unheated)
            throw new FormatException("Heated recipes are not supported yet");
        var ingredients = new List<ItemIngredient>();
        foreach (JsonValue ingredient in ReadList(json, "ingredients"))
            ingredients.Add(new ItemIngredient(IngredientRegistry.Resolve(ingredient)));
        var results = new List<ProcessingResult>();
        foreach (JsonValue result in ReadList(json, "results"))
            results.Add(ProcessingResult.Read(result));
        return new ProcessingRecipe(ingredients, results, (int)JavaData.JsonNumber(json, "processing_time", 0.0));
    }

    internal static ProcessingRecipe FromCrafting(IReadOnlyList<ItemInstance> crafting, ItemInstance result)
    {
        var ingredients = new List<ItemIngredient>(crafting.Count);
        foreach (ItemInstance ingredient in crafting)
            ingredients.Add(new ItemIngredient(ingredient));
        return new ProcessingRecipe(ingredients, new List<ProcessingResult> { new(result, 1.0f) }, 0);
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

    private static List<JsonValue> ReadList(JsonValue json, string name)
    {
        JsonValue list = JavaData.JsonMember(json, name);
        if (list == null || list.Type != JsonValueType.Array || list.Items.Count == 0)
            throw new FormatException("Expected a list of " + name);
        return list.Items;
    }
}
