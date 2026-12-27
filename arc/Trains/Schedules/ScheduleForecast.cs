using System;
using System.Collections.Generic;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Schedules.Conditions;
using ArcCreate.Trains.Schedules.Instructions;

namespace ArcCreate.Trains.Schedules;

internal sealed class ScheduleForecast
{
    private const int Never = -2;

    private readonly Train _train;
    private readonly List<Departure> _departures;

    internal ScheduleForecast(Train train, List<Departure> departures)
    {
        _train = train;
        _departures = departures;
    }

    private ScheduleRunner Runner => _train.Runner;
    private Schedule Schedule => Runner.Schedule;

    internal void Predict()
    {
        int count = Schedule.Steps.Count;
        if (count == 0)
            return;
        string title = Runner.Title;
        int ticks = PredictCurrent(title);
        for (int i = 1; i < count; i++)
        {
            int index = (i + Runner.Current) % count;
            if (index == 0 && !Schedule.IsCyclic)
                break;
            if (Schedule.Steps[index].Instruction is TitleInstruction change)
                title = change.Title;
            else
                ticks = PredictStep(index, title, ticks);
        }
    }

    private int PredictCurrent(string title)
    {
        int current = Runner.Current;
        if (Runner.Phase == SchedulePhase.Waiting || current >= Schedule.Steps.Count)
        {
            if (_train.Station is { } station)
                Add(current, station.Name, title, 0);
            return MeasureStay(current);
        }

        if (_train.Navigation.Destination is not { } destination)
            return PredictStep(current, title, 0);
        int ticks = MeasureTrip(current);
        Add(current, destination.Name, title, ticks);
        int stay = MeasureStay(current);
        return stay == Never ? Never : ticks + stay;
    }

    private int MeasureTrip(int step)
    {
        TrainEngine engine = _train.Engine;
        Navigation navigation = _train.Navigation;
        double speed = Math.Min(engine.Throttle * engine.TopSpeed, (engine.TopSpeed + engine.TopTurnSpeed) / 2.0);
        int ticks = (int)(navigation.Distance / speed) * 2;
        if (navigation.StartDistance == 0.0 || Runner.Trips[step] <= 0)
            return ticks;
        double share = Math.Clamp(navigation.Distance / navigation.StartDistance, 0.0, 1.0);
        return (ticks + (int)(Runner.Trips[step] * share)) / 2;
    }

    private int PredictStep(int index, string title, int ticks)
    {
        if (Schedule.Steps[index].Instruction is not TravelInstruction travel)
            return ticks;
        int stay = MeasureStay(index);
        if (ticks < 0)
        {
            Add(index, travel.Station, title, ticks);
            return Math.Min(ticks, stay);
        }

        int trip = Runner.Trips[index];
        ticks = trip == ScheduleRunner.Unknown ? Departure.Unknown : ticks + trip;
        Add(index, travel.Station, title, ticks);
        if (stay == Never)
            return Never;
        return ticks == Departure.Unknown ? ticks : ticks + stay;
    }

    private int MeasureStay(int index)
    {
        if (index >= Schedule.Steps.Count)
        {
            if (!Schedule.IsCyclic)
                return Never;
            index = 0;
        }

        foreach (List<WaitCondition> wait in Schedule.Steps[index].Waits)
            if (MeasureDelays(wait) is { } ticks)
                return ticks;
        return Never;
    }

    private static int? MeasureDelays(List<WaitCondition> wait)
    {
        int ticks = 0;
        foreach (WaitCondition condition in wait)
        {
            if (condition is not DelayCondition delay)
                return null;
            ticks += delay.Ticks;
        }

        return ticks;
    }

    private void Add(int index, string station, string title, int ticks)
    {
        if (ticks == Never)
            return;
        int count = Schedule.Steps.Count;
        if (index >= count && !Schedule.IsCyclic)
            title = string.Empty;
        else if (string.IsNullOrWhiteSpace(title))
            title = FindNextStation(index % count);
        _departures.Add(new Departure(_train, ticks, title, station));
    }

    private string FindNextStation(int index)
    {
        int count = Schedule.Steps.Count;
        for (int i = 1; i < count; i++)
            if (Schedule.Steps[(index + i) % count].Instruction is TravelInstruction travel)
                return travel.Station.Replace("*", "", StringComparison.Ordinal).Trim();
        return string.Empty;
    }
}
