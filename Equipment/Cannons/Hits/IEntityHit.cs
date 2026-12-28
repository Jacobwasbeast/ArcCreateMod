using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcCreate.Equipment.Cannons.Hits;

internal interface IEntityHit
{
    bool Strike(ItemInstance ammo, Entity target);
}
