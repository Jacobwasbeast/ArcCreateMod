using System.Collections.Generic;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Schedules.Settings;
using ArcCreate.Trains.Stations;

namespace ArcCreate.Trains.Schedules.Instructions;

internal abstract class MailInstruction : Instruction
{
    protected MailInstruction(string name, params PartSetting[] settings) : base(name, settings)
    {
    }

    internal override bool HasWait => true;

    internal override Route Start(Train train)
    {
        if (!train.Runner.FindDriver())
            return null;
        var stations = new List<StationPoint>();
        foreach (EdgePoint point in train.Graph.Points)
            if (point is StationPoint station && IsWanted(train, station))
                stations.Add(station);
        if (stations.Count == 0)
        {
            SkipStop(train);
            return null;
        }

        if (train.Station is { } reached && stations.Contains(reached))
            return Route.Stay(reached);
        if (train.Navigation.FindRoute(stations, null) is { } route)
            return route;
        train.Status.FailNavigation("no_path");
        train.Runner.Rest();
        return null;
    }

    protected abstract bool IsWanted(Train train, StationPoint station);

    protected abstract void SkipStop(Train train);
}
