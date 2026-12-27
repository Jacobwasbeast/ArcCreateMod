using ConsolesForever.Entities.Players;

namespace ArcCreate.Settings;

internal interface IOwned
{
    bool IsOwnedBy(Player player);
}
