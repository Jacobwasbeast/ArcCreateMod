using System.Collections.Generic;
using ArcCreate.Processing;

namespace ArcCreate.Assemblies;

internal sealed class AssemblyStep
{
    internal AssemblyStep(RecipeBook book, ProcessingRecipe recipe)
    {
        Book = book;
        Recipe = recipe;
        Choices = new List<ProcessingRecipe> { recipe };
    }

    internal RecipeBook Book { get; }
    internal ProcessingRecipe Recipe { get; }
    internal List<ProcessingRecipe> Choices { get; }
}
