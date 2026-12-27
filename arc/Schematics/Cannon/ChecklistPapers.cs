using System;
using System.Collections.Generic;
using ConsolesForever.Items;

namespace ArcCreate.Schematics.Cannon;

internal static class ChecklistPapers
{
    private static readonly Dictionary<Item, Func<MaterialList, ItemInstance>> s_writers = new();

    internal static void Register(Item paper, Func<MaterialList, ItemInstance> write) => s_writers.Add(paper, write);

    internal static bool Has(Item paper) => s_writers.ContainsKey(paper);

    internal static ItemInstance Write(Item paper, MaterialList list) => s_writers[paper](list);
}
