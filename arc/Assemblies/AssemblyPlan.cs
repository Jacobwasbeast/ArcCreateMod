using System.Collections.Generic;
using ArcCreate.Processing;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Assemblies;

internal sealed class AssemblyPlan
{
    private const string StateTag = "SequencedAssembly";
    private const string RecipeTag = "id";
    private const string StepTag = "Step";
    private const string ProgressTag = "Progress";

    private readonly string _id;
    private readonly Item _unfinished;
    private readonly AssemblyStep[] _steps;

    internal AssemblyPlan(string id, AssemblyRecipe recipe)
    {
        _id = id;
        _unfinished = recipe.Unfinished.GetItem();
        Length = recipe.Sequence.Count;
        _steps = new AssemblyStep[Length * recipe.Loops];
        for (int i = 0; i < _steps.Length; i++)
        {
            AssemblyStep step = recipe.Sequence[i % Length];
            ProcessingRecipe made = i == _steps.Length - 1
                ? step.Recipe.AsStep(recipe.Ingredient, recipe.Results, true)
                : step.Recipe.AsStep(recipe.Ingredient, MakeUnfinished(recipe, i + 1), false);
            _steps[i] = new AssemblyStep(step.Book, made);
        }
    }

    internal int Length { get; }
    internal int StepCount => _steps.Length;
    internal AssemblyStep First => _steps[0];

    internal static string GetPlanId(ItemInstance stack)
    {
        return stack.Tag != null && stack.Tag.Contains(StateTag)
            ? stack.Tag.GetCompound(StateTag).GetString(RecipeTag)
            : null;
    }

    internal static int GetStepsDone(ItemInstance stack) => stack.Tag.GetCompound(StateTag).GetInt(StepTag);

    internal static float GetProgress(ItemInstance stack)
    {
        return stack.Tag == null ? 0.0f : stack.Tag.GetCompound(StateTag).GetFloat(ProgressTag);
    }

    internal AssemblyStep StepAt(int index) => _steps[index % _steps.Length];

    internal AssemblyStep NextFor(ItemInstance stack)
    {
        int done = GetStepsDone(stack);
        return stack.GetItem() == _unfinished && done >= 0 ? StepAt(done) : null;
    }

    private List<ProcessingResult> MakeUnfinished(AssemblyRecipe recipe, int done)
    {
        var state = new CompoundTag();
        state.PutString(RecipeTag, _id);
        state.PutInt(StepTag, done);
        state.PutFloat(ProgressTag, (float)done / _steps.Length);
        ItemInstance unfinished = recipe.Unfinished.Copy();
        unfinished.Tag ??= new CompoundTag();
        unfinished.Tag.Put(StateTag, state);
        return new List<ProcessingResult> { new(unfinished, 1.0f) };
    }
}
