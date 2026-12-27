using System.Collections.Generic;
using ArcCreate.Kinetics;
using ArcCreate.Processing;
using ConsolesForever.Items;

namespace ArcCreate.Machines;

public abstract class BasinMachineBlockEntity : KineticBlockEntity
{
    private bool _checkNeeded = true;
    private bool _basinLost;

    protected ProcessingRecipe CurrentRecipe { get; private set; }
    protected BasinBlockEntity Basin => Level.GetBlockEntity(Pos.Below(2)) as BasinBlockEntity;
    protected abstract RecipeBook Recipes { get; }
    protected abstract bool IsRunning { get; }
    protected bool CanWork => Speed != 0.0f && IsFastEnough;

    internal void ScheduleCheck() => _checkNeeded = true;

    internal void LoseBasin() => _basinLost = true;

    internal void Begin()
    {
        StartBasin();
        RequestSync();
    }

    protected abstract void StartBasin();

    protected abstract void StopBasin();

    protected abstract void Work();

    protected override void OnSpeedChanged(float before)
    {
        base.OnSpeedChanged(before);
        ScheduleCheck();
    }

    protected override void TickServer()
    {
        base.TickServer();
        if (IsRemoved())
            return;
        if (_basinLost)
        {
            _basinLost = false;
            StopBasin();
            RequestSync();
            return;
        }

        if (_checkNeeded)
        {
            _checkNeeded = false;
            Check();
        }

        Work();
    }

    protected bool CanRepeat() => CurrentRecipe != null && Basin is { IsClear: true } basin &&
                                  basin.CanMake(CurrentRecipe);

    protected bool MakeRecipe()
    {
        if (CurrentRecipe == null || Basin is not { } basin)
            return false;
        return basin.Make(CurrentRecipe);
    }

    private void Check()
    {
        if (!CanWork || IsRunning || Basin is not { IsClear: true } basin || basin.IsEmpty)
            return;
        CurrentRecipe = FindRecipe(basin);
        if (CurrentRecipe == null)
            return;
        StartBasin();
        RequestSync();
    }

    private ProcessingRecipe FindRecipe(BasinBlockEntity basin)
    {
        ProcessingRecipe best = null;
        MachineInventory inventory = basin.Inventory;
        for (uint slot = 0; slot < inventory.GetContainerSize(); slot++)
        {
            ItemInstance stack = inventory.GetItem(slot);
            if (stack.IsEmpty())
                continue;
            best = FindBest(Recipes.StartingWith(stack.GetItem()), basin, best);
        }

        return FindBest(Recipes.WithoutItems(), basin, best);
    }

    private static ProcessingRecipe FindBest(List<ProcessingRecipe> candidates, BasinBlockEntity basin,
        ProcessingRecipe best)
    {
        foreach (ProcessingRecipe recipe in candidates)
            if ((best == null || recipe.IngredientCount > best.IngredientCount) && basin.CanMake(recipe))
                best = recipe;
        return best;
    }
}
