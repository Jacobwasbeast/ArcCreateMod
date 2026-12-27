using System;
using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Fluids;
using ArcCreate.Processing;
using ConsolesForever.Nbt;

namespace ArcCreate.Machines;

public sealed class BasinFluids : IStorage<FluidVariant>
{
    private const string CellTag = "Cell";
    private const int Inputs = 2;
    private const int Outputs = 2;

    private readonly EasedLevel[] _shown = new EasedLevel[Inputs + Outputs];

    internal BasinFluids(Action changed)
    {
        for (int i = 0; i < Cells.Length; i++)
        {
            Cells[i] = new FluidCell(FluidConstants.Bucket, changed);
            _shown[i] = new EasedLevel();
        }
    }

    internal FluidCell[] Cells { get; } = new FluidCell[Inputs + Outputs];

    internal bool IsEmpty
    {
        get
        {
            foreach (FluidCell cell in Cells)
                if (!cell.IsEmpty)
                    return false;
            return true;
        }
    }

    public long Insert(FluidVariant resource, long maxAmount, Transaction transaction)
    {
        return Insert(resource, maxAmount, transaction, 0, Inputs);
    }

    private long InsertResult(FluidVariant resource, long maxAmount, Transaction transaction)
    {
        return Insert(resource, maxAmount, transaction, Inputs, Cells.Length);
    }

    public long Extract(FluidVariant resource, long maxAmount, Transaction transaction)
    {
        long taken = 0;
        for (int i = Cells.Length - 1; i >= 0 && taken < maxAmount; i--)
            taken += Cells[i].Extract(resource, maxAmount - taken, transaction);
        return taken;
    }

    public void GetViews(Transaction transaction, List<IStorageView<FluidVariant>> views)
    {
        for (int i = Cells.Length - 1; i >= 0; i--)
            if (!Cells[i].IsEmpty)
                views.Add(Cells[i]);
    }

    internal bool Exchange(ProcessingRecipe recipe, bool keepsResults, Transaction transaction)
    {
        foreach (FluidIngredient ingredient in recipe.Fluids)
            if (!Use(ingredient, transaction))
                return false;
        if (!keepsResults)
            return true;
        foreach (FluidResult result in recipe.FluidResults)
            if (InsertResult(result.Fluid, result.Amount, transaction) != result.Amount)
                return false;
        return true;
    }

    private bool Use(FluidIngredient ingredient, Transaction transaction)
    {
        long left = ingredient.Amount;
        foreach (FluidCell cell in Cells)
            if (left > 0 && ingredient.Matches(cell.Resource))
                left -= cell.Extract(cell.Resource, left, transaction);
        return left == 0;
    }

    internal float GetShown(int cell, float partialTicks) => _shown[cell].Get(partialTicks);

    internal void Tick()
    {
        foreach (EasedLevel level in _shown)
            level.Tick();
    }

    internal void Show()
    {
        for (int i = 0; i < Cells.Length; i++)
            _shown[i].Aim(Cells[i].Fill);
    }

    internal void Load(CompoundTag tag)
    {
        for (int i = 0; i < Cells.Length; i++)
            Cells[i].Load(tag.GetCompound(CellTag + i));
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        for (int i = 0; i < Cells.Length; i++)
            if (!Cells[i].IsEmpty)
                tag.Put(CellTag + i, Cells[i].Save());
        return tag;
    }

    private long Insert(FluidVariant resource, long maxAmount, Transaction transaction, int from, int to)
    {
        for (int i = from; i < to; i++)
            if (Cells[i].Resource.Equals(resource))
                return Cells[i].Insert(resource, maxAmount, transaction);
        for (int i = from; i < to; i++)
            if (Cells[i].IsEmpty)
                return Cells[i].Insert(resource, maxAmount, transaction);
        return 0;
    }
}
