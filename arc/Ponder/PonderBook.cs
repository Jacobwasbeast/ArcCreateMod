using System;
using System.Collections.Generic;

namespace ArcCreate.Ponder;

internal static class PonderBook
{
    private static readonly Dictionary<string, List<PonderEntry>> s_entries = new(StringComparer.Ordinal);
    private static readonly List<PonderEntry> s_none = new();

    internal static IReadOnlyDictionary<string, List<PonderEntry>> All => s_entries;

    internal static IReadOnlyList<PonderEntry> Find(string item) => s_entries.GetValueOrDefault(item, s_none);

    internal static PonderChapter For(params string[] items) => new(items);

    internal static void Add(string item, PonderEntry entry)
    {
        if (!s_entries.TryGetValue(item, out List<PonderEntry> entries))
        {
            entries = new List<PonderEntry>();
            s_entries.Add(item, entries);
        }

        entries.Add(entry);
    }
}
