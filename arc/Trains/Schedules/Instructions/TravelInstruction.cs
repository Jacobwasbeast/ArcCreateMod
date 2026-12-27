using System.Collections.Generic;
using ArcCreate.Notices;
using ArcCreate.Packages;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Schedules.Settings;
using ArcCreate.Trains.Stations;
using ConsolesForever.Items;

namespace ArcCreate.Trains.Schedules.Instructions;

internal sealed class TravelInstruction : Instruction
{
    private const int LongestName = 50;

    private static readonly string[] s_hints =
    {
        InstructionKeys + "filter_edit_box_1", InstructionKeys + "filter_edit_box_2",
        InstructionKeys + "filter_edit_box_3"
    };

    private readonly TextSetting _station;

    internal TravelInstruction() : this(new TextSetting("Text", InstructionKeys + "filter_edit_box", LongestName))
    {
    }

    private TravelInstruction(TextSetting station) : base("destination", station)
    {
        _station = station;
    }

    internal string Station
    {
        get => _station.Text;
        set => _station.Text = value;
    }

    internal override ItemInstance Icon => new(CreateStations.Station);
    internal override string Summary => Phrase.Of(InstructionKeys + "destination.summary") + " " + _station.Text;
    internal override IReadOnlyList<string> Hints => s_hints;
    internal override bool HasWait => true;

    internal bool Fits(string station) => station == _station.Text || AddressPattern.Matches(_station.Text, station);

    internal override Route Start(Train train)
    {
        if (!train.Runner.FindDriver())
            return null;
        if (train.Station is { } reached && Fits(reached.Name))
            return new Route(reached, 0.0, 0.0, TrackPath.Empty, false);
        var stations = new List<StationPoint>();
        foreach (EdgePoint point in train.Graph.Points)
            if (point is StationPoint station && Fits(station.Name))
                stations.Add(station);
        Route route = stations.Count == 0 ? null : train.Navigation.FindRoute(stations, null);
        if (route != null)
            return route;
        if (stations.Count == 0)
            train.Status.FailNavigation("no_match", _station.Text);
        else
            train.Status.FailNavigation("no_path");
        train.Runner.Rest();
        return null;
    }
}
