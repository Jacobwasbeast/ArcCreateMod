using System;
using ConsolesForever.Items;

namespace ArcCreate.Belts;

internal interface IItemCarrier
{
    ItemInstance TakeCentred(Predicate<ItemInstance> accepts);
}
