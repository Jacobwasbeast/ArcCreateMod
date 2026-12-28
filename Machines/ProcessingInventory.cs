using System;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Machines;

public sealed class ProcessingInventory : MachineInventory
{
    private const int Outputs = 31;
    private const int StackSize = 64;

    private readonly Func<int> _limit;

    internal ProcessingInventory(string id, Predicate<ItemInstance> accepts, Action changed, Func<int> limit = null)
        : base(id, 1, Outputs, accepts, changed)
    {
        _limit = limit;
    }

    public override int GetMaxStackSize() => _limit?.Invoke() ?? StackSize;

    public override bool CanTakeItemThroughFace(int slot, ItemInstance item, Direction face) => false;

    internal void SetInput(ItemInstance stack)
    {
        ClearContent();
        Items[0] = stack;
        SetChanged();
    }

    internal void Return(ItemInstance stack)
    {
        for (int i = InputCount; i < Size; i++)
        {
            if (!Items[i].IsEmpty())
                continue;
            Items[i] = stack;
            return;
        }
    }
}
