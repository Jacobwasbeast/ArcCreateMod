using ConsolesForever.Core;

namespace ArcCreate.Belts;

public interface IBeltTarget
{
    bool CanReceive(Direction movement);

    void Receive(BeltItem item, Direction movement);
}
