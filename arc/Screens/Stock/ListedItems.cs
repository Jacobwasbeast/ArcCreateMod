using System.Collections.Generic;
using ArcCreate.Equipment.Clipboards;
using ArcCreate.Packages.Orders;
using ConsolesForever.Items;

namespace ArcCreate.Screens.Stock;

internal static class ListedItems
{
    internal static List<CountedItem> Read(ItemInstance held)
    {
        if (held.GetItem() is not ClipboardItem || ClipboardContent.Of(held) is not { } content)
            return null;
        var listed = new ItemSummary();
        bool hasPictures = false;
        foreach (List<ClipboardEntry> page in content.Pages)
            foreach (ClipboardEntry entry in page)
            {
                hasPictures |= !entry.Icon.IsEmpty();
                if (!entry.Icon.IsEmpty() && entry.Amount > 0)
                    listed.Add(entry.Icon, entry.Amount);
            }

        return hasPictures ? new List<CountedItem>(listed.All) : null;
    }
}
