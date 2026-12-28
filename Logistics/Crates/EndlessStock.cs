using ConsolesForever.Items;
using ConsolesForever.Util;

namespace ArcCreate.Logistics.Crates;

internal static class EndlessStock
{
    internal const int Slots = 2;

    internal static void Fill(NonNullList<ItemInstance> items, ItemInstance supplied)
    {
        ItemInstance stack = ItemInstance.Empty;
        if (!supplied.IsEmpty())
        {
            stack = supplied.Copy();
            stack.SetCount(stack.GetMaxStackSize());
        }

        items.Set(0, stack);
        items.Set(1, ItemInstance.Empty);
    }
}
