using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Carriages;
using ArcCreate.Trains.Stations;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Server.Levels;

namespace ArcCreate.Trains.Schedules.Conditions;

internal sealed class UnloadedCondition : StationCondition
{
    internal UnloadedCondition() : base("unloaded")
    {
    }

    internal override ItemInstance Icon => new(CreateStations.Station);

    protected override bool IsMet(ServerLevel level, BlockPos station)
    {
        return !ActiveChunks.Contains(level, Vector3d.CentreOf(station));
    }
}
