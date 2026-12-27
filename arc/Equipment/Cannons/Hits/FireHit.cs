using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcCreate.Equipment.Cannons.Hits;

internal sealed class FireHit : IEntityHit
{
    private const int TicksPerSecond = 20;

    private readonly int _ticks;

    internal FireHit(int seconds)
    {
        _ticks = seconds * TicksPerSecond;
    }

    public bool Strike(ItemInstance ammo, Entity target)
    {
        target.RemainingFireTicks = _ticks;
        return false;
    }
}
