using System;
using System.Collections.Generic;
using Arc.Api.Recipes;
using Arc.Api.Util;
using ArcCreate.Processing;
using ConsolesForever.Items;
using ConsolesForever.Packs;
using ConsolesForever.Util.Io;

namespace ArcCreate.Assemblies;

internal sealed class AssemblyRecipe
{
    private const double UsualLoops = 5.0;

    private AssemblyRecipe(ItemIngredient ingredient, ItemInstance unfinished, List<AssemblyStep> sequence,
        List<ProcessingResult> results, int loops)
    {
        Ingredient = ingredient;
        Unfinished = unfinished;
        Sequence = sequence;
        Results = results;
        Loops = loops;
    }

    internal ItemIngredient Ingredient { get; }
    internal ItemInstance Unfinished { get; }
    internal List<AssemblyStep> Sequence { get; }
    internal List<ProcessingResult> Results { get; }
    internal int Loops { get; }

    internal static AssemblyRecipe Read(JsonValue json)
    {
        var sequence = new List<AssemblyStep>();
        foreach (JsonValue step in ProcessingRecipe.ReadList(json, "sequence"))
            sequence.Add(ReadStep(step));
        var results = new List<ProcessingResult>();
        foreach (JsonValue result in ProcessingRecipe.ReadList(json, "results"))
            results.Add(ProcessingResult.Read(result));
        int loops = (int)JavaData.JsonNumber(json, "loops", UsualLoops);
        if (loops < 1)
            throw new FormatException("Invalid number of loops " + loops);
        return new AssemblyRecipe(
            new ItemIngredient(IngredientRegistry.Resolve(JavaData.JsonMember(json, "ingredient"))),
            ProcessingResult.Read(JavaData.JsonMember(json, "transitional_item")).Largest, sequence, results, loops);
    }

    private static AssemblyStep ReadStep(JsonValue json)
    {
        string type = JavaData.JsonString(json, "type");
        RecipeBook book = ProcessingRecipes.FindAssembling(new Identifier(type).GetPath()) ??
                          throw new FormatException("No assembly step can be made by " + type);
        return new AssemblyStep(book, ProcessingRecipe.Read(json));
    }
}
