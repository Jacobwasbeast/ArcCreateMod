using System.Collections.Generic;
using ConsolesForever.Items;

namespace ArcCreate.Belts;

public interface IBeltProcessor
{
    bool Catch(ItemInstance stack);

    bool Hold(ItemInstance stack, List<ItemInstance> results);
}
