using System;
using System.Collections.Generic;
using System.Text;
using ArcCreate.Equipment.Clipboards;
using ArcCreate.Worlds;

namespace ArcCreate.Screens.Clipboards;

internal sealed class ClipboardPages
{
    private const int EntrySize = 64;
    private const int Reserve = 4000;

    private readonly List<List<ClipboardEntry>> _pages;

    internal ClipboardPages(ClipboardContent content, int page)
    {
        _pages = content?.Pages ?? new List<List<ClipboardEntry>>();
        IsReadOnly = content?.IsReadOnly == true;
        if (_pages.Count == 0)
            _pages.Add(new List<ClipboardEntry>());
        Page = Math.Clamp(page, 0, _pages.Count - 1);
    }

    internal bool IsReadOnly { get; }
    internal int Page { get; private set; }
    internal int Count => _pages.Count;
    internal List<ClipboardEntry> Entries => _pages[Page];
    internal bool HasPrevious => Page > 0;
    internal bool HasNext => Page + 1 < Count || !IsReadOnly && Count < ClipboardContent.MostPages;
    internal bool IsLast => Page + 1 >= Count;

    internal bool HasRoom
    {
        get
        {
            int size = Reserve;
            foreach (List<ClipboardEntry> page in _pages)
                foreach (ClipboardEntry entry in page)
                    size += EntrySize + Encoding.UTF8.GetByteCount(entry.Text);
            return size <= PacketSize.Largest;
        }
    }

    internal bool HasChecked
    {
        get
        {
            foreach (ClipboardEntry entry in Entries)
                if (entry.IsChecked)
                    return true;
            return false;
        }
    }

    internal bool Turn(int step)
    {
        if (step > 0 ? !HasNext : !HasPrevious)
            return false;
        Page += step;
        if (Page == Count)
            _pages.Add(new List<ClipboardEntry>());
        if (step < 0 && _pages[Page + 1].TrueForAll(entry => entry.IsBlank))
            _pages.RemoveAt(Page + 1);
        return true;
    }

    internal bool EraseChecked() => !IsReadOnly && Entries.RemoveAll(entry => entry.IsChecked) > 0;

    internal ClipboardContent Collect()
    {
        var content = new ClipboardContent { Kind = ClipboardKind.Written };
        for (int page = 0; page < Count; page++)
        {
            List<ClipboardEntry> kept = _pages[page].FindAll(entry => !entry.IsBlank);
            if (kept.Count == 0)
                continue;
            if (page == Page)
                content.Page = content.Pages.Count;
            content.Pages.Add(kept);
        }

        return content.Pages.Count == 0 ? null : content;
    }
}
