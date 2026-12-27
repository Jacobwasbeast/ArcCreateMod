using System.Collections.Generic;
using ArcCreate.Equipment.Clipboards;
using ConsolesForever.Items;
using ConsolesForever.Util.Text;

namespace ArcCreate.Schematics.Cannon;

internal static class ChecklistClipboard
{
    private const int EntriesPerPage = 7;
    private const int MostPages = 28;
    private const string PageEnd = ">>>";

    internal static ItemInstance Write(MaterialList list)
    {
        var content = new ClipboardContent { Kind = ClipboardKind.Written, IsReadOnly = true };
        var page = new List<ClipboardEntry>();
        content.Pages.Add(page);
        if (list.IsPartial)
            page.Add(new ClipboardEntry(L10N.GetString("create.materialChecklist.blocksNotLoaded")));
        int written = 0;
        foreach (MaterialEntry entry in list.GetEntries())
        {
            if (written == EntriesPerPage)
            {
                if (content.Pages.Count == MostPages)
                    break;
                page.Add(new ClipboardEntry(PageEnd, entry.IsReady));
                content.Pages.Add(page = new List<ClipboardEntry>());
                written = 0;
            }

            written++;
            page.Add(new ClipboardEntry(entry.Name + "\n" + entry.Count, entry.IsReady)
            {
                Icon = entry.Item,
                Amount = entry.Missing
            });
        }

        var clipboard = new ItemInstance(CreateClipboards.Clipboard);
        ClipboardContent.Put(clipboard, content);
        clipboard.SetHoverName(L10N.GetString("create.materialChecklist"));
        return clipboard;
    }
}
