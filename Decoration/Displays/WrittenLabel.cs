using System.Collections.Generic;
using ArcCreate.Equipment.Clipboards;
using ConsolesForever.Items;
using GameItems = ConsolesForever.Items.Items;

namespace ArcCreate.Decoration.Displays;

internal static class WrittenLabel
{
    internal static bool Is(ItemInstance stack)
    {
        return stack?.GetItem() is ClipboardItem || stack?.GetItem() == GameItems.NameTag && stack.HasCustomHoverName();
    }

    internal static List<string> ReadLines(ItemInstance stack)
    {
        var lines = new List<string>();
        if (stack.GetItem() is not ClipboardItem)
            lines.Add(stack.GetHoverName());
        else if (ClipboardContent.Of(stack) is { } content && content.Page >= 0 && content.Page < content.Pages.Count)
            foreach (ClipboardEntry entry in content.Pages[content.Page])
                lines.AddRange(entry.Text.Split('\n'));
        return lines;
    }
}
