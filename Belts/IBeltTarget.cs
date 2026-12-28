using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Belts;

public interface IBeltTarget
{
    bool CarriesFunnels { get; }

    bool AcceptsFrom(Direction movement);

    bool CanReceive(Direction movement);

    int CountRoom(ItemInstance stack, Direction movement);

    void Receive(BeltItem item, Direction movement);
}
