using System;
using System.Collections.Generic;
using ConsolesForever.Items;

namespace ArcCreate.Ponder;

internal static class PonderBook
{
    private static readonly Dictionary<string, List<PonderEntry>> s_entries = new(StringComparer.Ordinal);
    private static readonly Dictionary<Item, string> s_names = new();

    internal static IReadOnlyDictionary<string, List<PonderEntry>> All => s_entries;

    internal static bool Has(string item) => s_entries.ContainsKey(item);

    internal static IReadOnlyList<PonderEntry> Get(string item) => s_entries[item];

    internal static string Find(ItemInstance stack)
    {
        if (s_names.Count == 0)
            foreach (string name in s_entries.Keys)
                if (Item.ByRegistryName(name) is { } item)
                    s_names.TryAdd(item, name);
        return stack.IsEmpty() ? null : s_names.GetValueOrDefault(stack.GetItem());
    }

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
