using System;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Machines;

public sealed class BasinInventory : MachineInventory
{
    private const int Inputs = 9;
    private const int Outputs = 9;

    internal BasinInventory(Action changed) : base("block.create.basin", Inputs, Outputs, _ => true, changed)
    {
    }

    public override bool CanTakeItemThroughFace(int slot, ItemInstance item, Direction face) => true;

    public override bool CanPlaceItem(int slot, ItemInstance item)
    {
        if (slot >= InputCount)
            return false;
        int firstFree = -1;
        for (int i = 0; i < InputCount; i++)
        {
            if (Items[i].IsEmpty())
                firstFree = firstFree < 0 ? i : firstFree;
            else if (IsSameItem(Items[i], item))
                return i == slot;
        }

        return firstFree == slot;
    }
}
