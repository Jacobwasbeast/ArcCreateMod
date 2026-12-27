using System;
using System.Collections.Generic;

namespace ArcCreate.Contraptions;

internal static class ContraptionTypes
{
    private static readonly Dictionary<string, Func<Contraption>> s_types = new();

    internal static void Register(string id, Func<Contraption> create) => s_types.Add(id, create);

    internal static Contraption Create(string id)
    {
        return s_types.TryGetValue(id, out Func<Contraption> create) ? create() : null;
    }
}
