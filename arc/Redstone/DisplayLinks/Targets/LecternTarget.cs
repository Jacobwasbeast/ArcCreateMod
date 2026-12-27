using System;
using System.Collections.Generic;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Items.Materials;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using GameItems = ConsolesForever.Items.Items;

namespace ArcCreate.Redstone.DisplayLinks.Targets;

internal sealed class LecternTarget : DisplayTarget
{
    private const int Pages = 50;
    private const int Letters = 256;
    private const int RowsPerPage = 8;
    private const string Title = "Printed Book";
    private const string Author = "Data Gatherer";

    internal override string LineKey => "create.display_target.page";

    internal override DisplaySpace Measure(Level level, BlockPos pos)
    {
        return new DisplaySpace(Pages, Letters) { EntriesPerRow = RowsPerPage };
    }

    internal override void Write(DisplayContext context, int line, IReadOnlyList<DisplayRow> rows)
    {
        if (context.TargetEntity is not LecternBlockEntity lectern || lectern.Book.IsEmpty())
            return;
        bool isChanged = lectern.Book.GetItem() is WritableBookItem;
        if (isChanged)
            lectern.Book = Sign(lectern.Book);
        if (lectern.Book.GetItem() is not WrittenBookItem)
            return;
        CompoundTag tag = lectern.Book.Tag ?? new CompoundTag();
        ListTag pages = tag.GetList(WrittenBookItem.TagPages, Tag.TagString).Copy();
        int count = Math.Max((rows.Count + RowsPerPage - 1) / RowsPerPage, 1);
        for (int page = pages.Size(); page < Math.Min(line, Pages); page++)
            pages.Add(new StringTag(""));
        for (int i = 0; i < count && i + line < Pages; i++)
        {
            if (i == 0)
                DisplayReservations.Reserve(lectern, line, context.Link.Pos);
            else if (DisplayReservations.IsReserved(lectern, i + line, context.Link.Pos))
                break;
            string text = Join(rows, i * RowsPerPage);
            if (i + line >= pages.Size())
                pages.Add(new StringTag(text));
            else if (pages.GetString(i + line) != text)
                pages.Set(i + line, new StringTag(text));
            else
                continue;
            isChanged = true;
        }

        if (!isChanged)
            return;
        tag.Put(WrittenBookItem.TagPages, pages);
        lectern.Book.SetTag(tag);
        lectern.PageCount = LecternBlockEntity.GetPageCount(lectern.Book);
        TargetUpdates.Send(lectern);
    }

    private static string Join(IReadOnlyList<DisplayRow> rows, int from)
    {
        var lines = new List<string>();
        for (int i = from; i < Math.Min(from + RowsPerPage, rows.Count); i++)
            lines.Add(rows[i].Text);
        return string.Join("\n", lines);
    }

    private static ItemInstance Sign(ItemInstance book)
    {
        var signed = new ItemInstance(GameItems.WrittenBook);
        CompoundTag tag = book.Tag?.Copy() ?? new CompoundTag();
        tag.PutString(WrittenBookItem.TagTitle, Title);
        tag.PutString(WrittenBookItem.TagAuthor, Author);
        tag.PutBoolean(WrittenBookItem.TagResolved, true);
        signed.SetTag(tag);
        return signed;
    }
}
