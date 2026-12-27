using ConsolesForever.Entities.Players;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Schematics.Stations;

internal sealed class StationItems : SimpleContainer
{
    private readonly StationBlockEntity _station;

    internal StationItems(StationBlockEntity station, int slots) : base("", slots)
    {
        _station = station;
    }

    public override void SetChanged()
    {
        base.SetChanged();
        _station.SetChanged();
    }

    public override bool StillValid(Player player) => _station.IsUsableBy(player);
}
