using System;
using System.Collections.Generic;
using System.Linq;
using Arc.Api.Brigadier.Builder;
using Arc.Api.Brigadier.Context;
using Arc.Api.Command;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Schedules;
using ArcCreate.Trains.Stations;
using ConsolesForever.Core;
using ConsolesForever.Server.Commands;
using ConsolesForever.Server.Players;

namespace ArcCreate.Commands;

internal sealed class RailwayReport
{
    private const int MostShown = 5;
    private const string Heading = "§6";
    private const string Detail = "§7";

    private readonly CommandSource _source;
    private readonly Vector3d _place;
    private readonly int _dimension;

    private RailwayReport(CommandSource source)
    {
        _source = source;
        _place = new Vector3d(source.X, source.Y, source.Z);
        _dimension = Railway.GetDimension(source.Level);
    }

    internal static LiteralArgumentBuilder<CommandSource> Build()
    {
        return CommandManager.Literal("trains").Requires(CreateCommands.IsOperator).Executes(Report);
    }

    private static int Report(CommandContext<CommandSource> context)
    {
        Railway railway = Railway.Server;
        var report = new RailwayReport(context.GetSource());
        report.Write($"{Heading}Track networks: {railway.Graphs.Count}, signal groups: {railway.Groups.Count}, " +
                     $"trains: {railway.Trains.All.Count}");
        report.WriteNearest("Nearest networks:", railway.Graphs, report.GetDistance, report.Describe);
        report.WriteNearest("Nearest trains:", railway.Trains.All, report.GetDistance, report.Describe);
        return railway.Trains.All.Count;
    }

    private void WriteNearest<T>(string heading, ICollection<T> all, Func<T, double> distance, Action<T> describe)
    {
        if (all.Count == 0)
            return;
        Write(Heading + heading);
        foreach (T shown in all.OrderBy(distance).Take(MostShown))
            describe(shown);
        if (all.Count > MostShown)
            Write($"{Detail}... and {all.Count - MostShown} more");
    }

    private void Describe(TrackGraph graph)
    {
        int signals = graph.Points.Count(point => point.Kind == EdgePointKind.Signal);
        Write($"{TrainIds.Shorten(graph.Id)}: {Count(graph.Nodes.Count, "node")}, " +
              $"{Count(signals, "signal")}, {Count(graph.Points.Count - signals, "station")}");
    }

    private void Describe(Train train)
    {
        Write($"{TrainIds.Shorten(train.Id)}: {TrainIds.NameOf(train)}, {Count(train.Carriages.Count, "carriage")}");
        var track = train.IsDerailed || train.Graph == null
            ? "Derailed"
            : "On network " + TrainIds.Shorten(train.Graph.Id);
        Write($"{Detail}  {track}{DescribeOwner(train)}, {DescribeTrip(train)}, {DescribeSchedule(train.Runner)}");
        foreach (int dimension in train.Carriages.SelectMany(carriage => carriage.Presences)
                     .Where(presence => presence.Place != null).Select(presence => presence.Dimension).Distinct())
            Write($"{Detail}  In {NameDimension(dimension)} near {FindPlace(train, dimension)}");
    }

    private static string DescribeOwner(Train train)
    {
        ServerPlayer owner = ConsolesForever.Server.MinecraftServer.Instance.Players.Players
            .Find(player => player.GetUUID() == train.Owner);
        return owner == null ? string.Empty : ", owned by " + owner.GetName();
    }

    private static string DescribeTrip(Train train)
    {
        if (train.Station is { } station)
            return "waiting at " + station.Name;
        return train.Navigation.Destination is StationPoint goal
            ? $"travelling to {goal.Name} ({(int)train.Navigation.Distance} m away)"
            : "not travelling";
    }

    private static string DescribeSchedule(ScheduleRunner runner)
    {
        if (runner.Schedule == null)
            return "no schedule";
        return $"schedule step {runner.Current + 1}{(runner.IsPaused ? " (paused)" : string.Empty)}";
    }

    private static string Count(int count, string name) => $"{count} {name}{(count == 1 ? string.Empty : "s")}";

    private static string FindPlace(Train train, int dimension)
    {
        CarriagePresence shown = train.Carriages.SelectMany(carriage => carriage.Presences)
            .First(presence => presence.Place != null && presence.Dimension == dimension);
        BlockPos pos = shown.Place.Value.ToBlockPos();
        return $"{pos.X} {pos.Y} {pos.Z}";
    }

    private static string NameDimension(int dimension)
    {
        return dimension switch
        {
            0 => "the Overworld",
            -1 => "the Nether",
            1 => "the End",
            _ => "dimension " + dimension
        };
    }

    private double GetDistance(TrackGraph graph)
    {
        double nearest = double.MaxValue;
        foreach (TrackNode node in graph.Nodes)
            if (node.Location.Dimension == _dimension)
                nearest = Math.Min(nearest, (node.Location.Position - _place).LengthSquared);
        return nearest;
    }

    private double GetDistance(Train train)
    {
        double nearest = double.MaxValue;
        foreach (Carriage carriage in train.Carriages)
            foreach (CarriagePresence presence in carriage.Presences)
                if (presence.Dimension == _dimension && presence.Place is { } place)
                    nearest = Math.Min(nearest, (place - _place).LengthSquared);
        return nearest;
    }

    private void Write(string text) => _source.SendFeedback(text, false);
}
