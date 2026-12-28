using System;
using System.Collections.Generic;
using Arc.Api.Recipes;
using Arc.Api.Transfer;
using ArcCreate.Burners;
using ArcCreate.Fluids;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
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
        : this(ingredients, new List<FluidIngredient>(), results, new List<FluidResult>(), duration, heat)
    {
    }

    private ProcessingRecipe(List<ItemIngredient> ingredients, List<FluidIngredient> fluids,
        List<ProcessingResult> results, List<FluidResult> fluidResults, int duration, HeatLevel heat)
    {
        Fluids = fluids;
        FluidResults = fluidResults;
        Ingredients = ingredients;
        Results = results;
        Duration = duration;
        MinimumHeat = heat;
    }

    public IReadOnlyList<ItemIngredient> Ingredients { get; }
    public IReadOnlyList<FluidIngredient> Fluids { get; }
    public IReadOnlyList<ProcessingResult> Results { get; }
    public IReadOnlyList<FluidResult> FluidResults { get; }
    public int Duration { get; }
    public HeatLevel MinimumHeat { get; }
    internal bool KeepsHeldItem { get; private init; }
    private bool MakesOneResult { get; init; }
    internal int IngredientCount => Ingredients.Count + Fluids.Count;

    internal static ProcessingRecipe Read(JsonValue json)
    {
        var ingredients = new List<ItemIngredient>();
        var fluids = new List<FluidIngredient>();
        foreach (JsonValue ingredient in ReadList(json, "ingredients"))
            if (FluidUnits.IsFluid(ingredient))
                fluids.Add(FluidIngredient.Read(ingredient));
            else
                ingredients.Add(new ItemIngredient(IngredientRegistry.Resolve(ingredient)));
        var results = new List<ProcessingResult>();
        var fluidResults = new List<FluidResult>();
        foreach (JsonValue result in ReadList(json, "results"))
            if (FluidUnits.IsFluid(result))
                fluidResults.Add(FluidResult.Read(result));
            else
                results.Add(ProcessingResult.Read(result));
        return new ProcessingRecipe(ingredients, fluids, results, fluidResults,
            (int)JavaData.JsonNumber(json, "processing_time", 0.0),
            ReadHeat(JavaData.JsonString(json, "heat_requirement", Unheated)))
        {
            KeepsHeldItem = JavaData.JsonBool(json, "keep_held_item", false)
        };
    }

    internal static ProcessingRecipe FromCrafting(IReadOnlyList<ItemInstance> crafting, ItemInstance result)
    {
        var ingredients = new List<ItemIngredient>(crafting.Count);
        foreach (ItemInstance ingredient in crafting)
            ingredients.Add(new ItemIngredient(ingredient));
        return new ProcessingRecipe(ingredients, new List<ProcessingResult> { new(result, 1.0f) }, 0,
            HeatLevel.None);
    }

    internal static ProcessingRecipe FromStonecutting(StonecutterRecipesRecipe recipe)
    {
        return new ProcessingRecipe(new List<ItemIngredient> { new(recipe.Ingredient) },
            new List<ProcessingResult> { new(StonecutterRecipes.Assemble(recipe), 1.0f) }, 0, HeatLevel.None);
    }

    internal static ProcessingRecipe FromBrewing(ItemIngredient ingredient, FluidVariant from, FluidVariant made)
    {
        return new ProcessingRecipe(new List<ItemIngredient> { ingredient },
            new List<FluidIngredient> { new(from, FluidConstants.Bucket) }, new List<ProcessingResult>(),
            new List<FluidResult> { new(made, FluidConstants.Bucket) }, 0, HeatLevel.Fading);
    }

    internal ProcessingRecipe AsStep(ItemIngredient first, List<ProcessingResult> results, bool makesOneResult)
    {
        var ingredients = new List<ItemIngredient>(Ingredients) { [0] = first };
        return new ProcessingRecipe(ingredients, new List<FluidIngredient>(Fluids), results, new List<FluidResult>(),
            Duration, MinimumHeat)
        {
            KeepsHeldItem = KeepsHeldItem,
            MakesOneResult = makesOneResult
        };
    }

    internal void Apply(int times, Random random, List<ItemInstance> results)
    {
        for (int i = 0; i < times; i++)
            if (MakesOneResult)
                Gather(results, ProcessingResult.PickOne(Results, random));
            else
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

    internal static List<JsonValue> ReadList(JsonValue json, string name)
    {
        JsonValue list = JavaData.JsonMember(json, name);
        if (list == null || list.Type != JsonValueType.Array || list.Items.Count == 0)
            throw new FormatException("Expected a list of " + name);
        return list.Items;
    }
}
