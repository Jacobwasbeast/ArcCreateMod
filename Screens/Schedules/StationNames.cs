using System;
using System.Collections.Generic;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Stations;

namespace ArcCreate.Screens.Schedules;

internal static class StationNames
{
    internal static List<string> Collect()
    {
        var names = new List<string>();
        foreach (TrackGraph graph in Railway.Client.Graphs)
            foreach (EdgePoint point in graph.Points)
                if (point is StationPoint { Name: { Length: > 0 } name } && !names.Contains(name))
                    names.Add(name);
        names.Sort(StringComparer.OrdinalIgnoreCase);
        return names;
    }
}
