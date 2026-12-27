using System;
using ArcCreate.Machines;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Crushing;

public sealed class CrusherInventory : MachineInventory
{
    private const int Outputs = 31;

    internal CrusherInventory(Predicate<ItemInstance> accepts, Action changed)
        : base("block.create.crushing_wheel_controller", 1, Outputs, accepts, changed)
    {
    }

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
