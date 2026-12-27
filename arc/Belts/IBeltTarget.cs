using ConsolesForever.Core;

namespace ArcCreate.Belts;

public interface IBeltTarget
{
    bool CarriesFunnels { get; }

    bool CanReceive(Direction movement);

    void Receive(BeltItem item, Direction movement);
}
