using System.Collections.Generic;

namespace ArcCreate.Ponder.Menus;

internal sealed record PonderRequest(string Item, IReadOnlyList<PonderEntry> Entries, int First = 0);
