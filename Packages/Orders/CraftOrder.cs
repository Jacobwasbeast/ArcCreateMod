using System.Collections.Generic;

namespace ArcCreate.Packages.Orders;

internal sealed record CraftOrder(IReadOnlyList<CountedItem> Pattern, int Count);
