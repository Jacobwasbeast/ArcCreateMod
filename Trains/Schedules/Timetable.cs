using System.Collections.Generic;
using ArcCreate.Packages;
using ArcCreate.Trains.Running;

namespace ArcCreate.Trains.Schedules;

internal sealed class Timetable
{
    private const int Lifetime = 20;

    private readonly RailwayTrains _trains;
    private readonly List<Departure> _departures = new();
    private int _age = Lifetime;

    internal Timetable(RailwayTrains trains)
    {
        _trains = trains;
    }

    internal void Tick() => _age++;

    internal List<Departure> Find(string stations, int most)
    {
        if (_age >= Lifetime)
            Refresh();
        var found = new List<Departure>();
        foreach (Departure departure in _departures)
        {
            if (found.Count == most)
                break;
            if (AddressPattern.Matches(stations, departure.Station))
                found.Add(departure);
        }

        return found;
    }

    private void Refresh()
    {
        _age = 0;
        _departures.Clear();
        foreach (Train train in _trains.All)
            if (train is { IsPaused: false, IsDerailed: false, Graph: not null, Runner.Schedule: not null })
                new ScheduleForecast(train, _departures).Predict();
        _departures.Sort(Departure.Compare);
    }
}
