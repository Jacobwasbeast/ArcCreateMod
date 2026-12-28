using System;
using ConsolesForever.Items;

namespace ArcCreate.Belts;

internal interface IItemCarrier
{
    bool HasCentred(float reach, Predicate<ItemInstance> accepts);

    ItemInstance TakeCentred(Predicate<ItemInstance> accepts);
}
