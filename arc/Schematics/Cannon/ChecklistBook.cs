using System.Collections.Generic;
using ConsolesForever.Items;
using ConsolesForever.Items.Materials;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Text;

namespace ArcCreate.Schematics.Cannon;

internal static class ChecklistBook
{
    private const int LinesPerPage = 13;
    private const int LettersPerLine = 18;
    private const int MostLetters = 240;
    private const int HeadingLines = 2;
    private const string Author = "Schematicannon";

    internal static ItemInstance Write(MaterialList list)
    {
        var pages = new ListTag();
        if (list.IsPartial)
            pages.Add(new StringTag(L10N.GetString("create.materialChecklist.blocksNotLoaded")));
        List<MaterialEntry> entries = list.GetEntries();
        string page = "";
        int lines = 0;
        for (int i = 0; i < entries.Count; i++)
        {
            MaterialEntry entry = entries[i];
            string text = GetText(entry);
            int needed = CountLines(entry.Name) + 1;
            bool isNewGroup = i == 0 || entries[i - 1].IsReady != entry.IsReady;
            if (isNewGroup || lines + needed > LinesPerPage || page.Length + text.Length > MostLetters)
            {
                if (page.Length > 0)
                    pages.Add(new StringTag(page));
                page = L10N.GetString(entry.IsReady ? "arccreate.checklist.ready" : "arccreate.checklist.needed") +
                       "\n\n";
                lines = HeadingLines;
            }

            page += text;
            lines += needed;
        }

        pages.Add(new StringTag(page));
        return MakeBook(pages);
    }

    private static string GetText(MaterialEntry entry)
    {
        int size = entry.Item.GetMaxStackSize();
        string count = " x" + entry.Shown;
        if (size > 1 && entry.Shown > size)
            count += " | " + entry.Shown / size + "x" + size + " +" + entry.Shown % size;
        return entry.Name + "\n" + count + "\n";
    }

    private static int CountLines(string name) => (name.Length + LettersPerLine - 1) / LettersPerLine;

    private static ItemInstance MakeBook(ListTag pages)
    {
        var tag = new CompoundTag();
        tag.PutString(WrittenBookItem.TagTitle, L10N.GetString("create.materialChecklist"));
        tag.PutString(WrittenBookItem.TagAuthor, Author);
        tag.PutBoolean(WrittenBookItem.TagResolved, true);
        tag.Put(WrittenBookItem.TagPages, pages);
        var book = new ItemInstance(Items.WrittenBook);
        book.SetTag(tag);
        return book;
    }
}
