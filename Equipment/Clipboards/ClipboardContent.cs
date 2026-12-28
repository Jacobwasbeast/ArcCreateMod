using System;
using System.Collections.Generic;
using ArcCreate.Worlds;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Equipment.Clipboards;

internal sealed class ClipboardContent
{
    internal const int MostPages = 51;

    private const int MostEntries = 32;
    private const int FullPage = 12;
    private const string ContentTag = "Clipboard";
    private const string KindTag = "Type";
    private const string PagesTag = "Pages";
    private const string EntriesTag = "Entries";
    private const string ReadOnlyTag = "Readonly";
    private const string PageTag = "PreviouslyOpenedPage";
    private const string CopiedTag = "CopiedValues";

    internal List<List<ClipboardEntry>> Pages { get; } = new();
    internal ClipboardKind Kind { get; set; }
    internal int Page { get; set; }
    internal bool IsReadOnly { get; init; }
    internal CompoundTag CopiedValues { get; set; }

    internal static ClipboardContent Of(ItemInstance item)
    {
        return FindTag(item) is { } tag ? Load(tag) : null;
    }

    internal static ClipboardKind GetKind(ItemInstance item)
    {
        return (ClipboardKind)(FindTag(item)?.GetInt(KindTag) ?? (int)ClipboardKind.Empty);
    }

    internal static CompoundTag FindCopiedValues(ItemInstance item)
    {
        return FindTag(item) is { } tag && tag.Contains(CopiedTag) ? tag.GetCompound(CopiedTag) : null;
    }

    internal static void Put(ItemInstance item, ClipboardContent content)
    {
        if (content != null)
        {
            if (!item.HasTag())
                item.SetTag(new CompoundTag());
            item.Tag.Put(ContentTag, content.Save());
        }
        else if (item.HasTag())
        {
            item.Tag.Remove(ContentTag);
            if (item.Tag.IsEmpty())
                item.SetTag(null);
        }
    }

    internal static ClipboardContent Load(CompoundTag tag)
    {
        var content = new ClipboardContent
        {
            Kind = (ClipboardKind)Math.Clamp(tag.GetInt(KindTag), (int)ClipboardKind.Empty,
                (int)ClipboardKind.Editing),
            Page = tag.GetInt(PageTag),
            IsReadOnly = tag.GetBoolean(ReadOnlyTag),
            CopiedValues = tag.Contains(CopiedTag) ? tag.GetCompound(CopiedTag) : null
        };
        ListTag pages = tag.GetList(PagesTag, Tag.TagCompound);
        for (int page = 0; page < pages.Size() && page < MostPages; page++)
        {
            ListTag entries = pages.GetCompound(page).GetList(EntriesTag, Tag.TagCompound);
            var loaded = new List<ClipboardEntry>();
            for (int entry = 0; entry < entries.Size() && entry < MostEntries; entry++)
                loaded.Add(ClipboardEntry.Load(entries.GetCompound(entry)));
            content.Pages.Add(loaded);
        }

        return content;
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        var pages = new ListTag();
        foreach (List<ClipboardEntry> page in Pages)
        {
            var entries = new ListTag();
            foreach (ClipboardEntry entry in page)
                entries.Add(entry.Save());
            var saved = new CompoundTag();
            saved.Put(EntriesTag, entries);
            pages.Add(saved);
        }

        tag.Put(PagesTag, pages);
        tag.PutInt(KindTag, (int)Kind);
        tag.PutInt(PageTag, Page);
        tag.PutBoolean(ReadOnlyTag, IsReadOnly);
        if (CopiedValues != null)
            tag.Put(CopiedTag, CopiedValues.Copy());
        return tag;
    }

    internal bool AddAddress(string address)
    {
        string text = ClipboardEntry.MarkAddress(address);
        if (Has(text) || Has(ClipboardEntry.MarkAddress(" " + address)))
            return false;
        return TryAdd(new ClipboardEntry(text));
    }

    internal void AddMissing(ClipboardContent source)
    {
        var missing = new List<ClipboardEntry>();
        foreach (List<ClipboardEntry> page in source.Pages)
            foreach (ClipboardEntry entry in page)
                if (!Has(entry.Text))
                    missing.Add(new ClipboardEntry(entry.Text, entry.IsChecked));
        foreach (ClipboardEntry entry in missing)
            if (!TryAdd(entry))
                return;
    }

    private static CompoundTag FindTag(ItemInstance item)
    {
        return item.Tag != null && item.Tag.Contains(ContentTag) ? item.Tag.GetCompound(ContentTag) : null;
    }

    private bool Has(string text)
    {
        foreach (List<ClipboardEntry> page in Pages)
            foreach (ClipboardEntry entry in page)
                if (entry.Text == text)
                    return true;
        return false;
    }

    private bool TryAdd(ClipboardEntry entry)
    {
        List<ClipboardEntry> page = FindFreePage();
        if (page == null || ClientTag.Measure(Save()) + ClientTag.Measure(entry.Save()) > PacketSize.Largest)
            return false;
        page.Add(entry);
        Kind = ClipboardKind.Written;
        return true;
    }

    private List<ClipboardEntry> FindFreePage()
    {
        foreach (List<ClipboardEntry> page in Pages)
            if (page.Count < FullPage)
                return page;
        if (Pages.Count >= MostPages)
            return null;
        var added = new List<ClipboardEntry>();
        Pages.Add(added);
        return added;
    }
}
