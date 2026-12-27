using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcCreate.Belts;

internal static class LandedItems
{
    internal static void Catch(IBeltTarget target, ItemEntity dropped, Direction movement)
    {
        if (dropped.Removed || !target.CanReceive(movement))
            return;
        var item = new BeltItem(dropped.GetItem().Copy(), dropped.Level.Random);
        target.Receive(item, movement);
        if (item.Stack.IsEmpty())
            dropped.Remove();
        else
            dropped.SetItem(item.Stack);
    }
}
