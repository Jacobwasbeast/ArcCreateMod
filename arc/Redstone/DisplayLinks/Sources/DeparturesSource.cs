using System;
using System.Collections.Generic;
using System.Globalization;
using ArcCreate.Advancements;
using ArcCreate.Decoration.Displays;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Schedules;
using ArcCreate.Trains.Stations;
using ConsolesForever.Nbt;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal sealed class DeparturesSource : DisplaySource
{
    private const string Keys = KeyPrefix + "station_summary.";
    private const string FilterName = "Filter";
    private const string NameRoomName = "NameColumn";
    private const string PlatformRoomName = "PlatformColumn";
    private const string Blank = " ";
    private const string Nothing = " . ";
    private const string Vague = " ~ ";
    private const char Any = '*';
    private const int TimeLetters = 4;
    private const int WidestNameShare = 73;
    private const int UsualNameShare = 50;
    private const int WidestPlatform = 16;
    private const int UsualPlatform = 3;
    private const int Second = 20;
    private const int Minute = 60;
    private const int SecondStep = 15;
    private const int FarthestTicks = 11700;

    private static readonly DisplayOption[] s_options =
    {
        new(FilterName, Keys + "filter"),
        new(NameRoomName, Keys + "train_name_column", 0, WidestNameShare, UsualNameShare) { Suffix = "%" },
        new(PlatformRoomName, Keys + "platform_column", 0, WidestPlatform, UsualPlatform)
    };

    internal DeparturesSource() : base("station_summary")
    {
    }

    internal override IReadOnlyList<DisplayOption> GetOptions(DisplayContext context) => s_options;

    internal override void Prepare(DisplayContext context, CompoundTag settings)
    {
        base.Prepare(context, settings);
        if (settings.GetString(FilterName).Length == 0 &&
            context.SourceEntity is StationBlockEntity { Station: { } point })
            settings.PutString(FilterName, point.Name);
    }

    internal override IReadOnlyList<DisplayRow> Read(DisplayContext context, DisplaySpace space)
    {
        if (!space.IsBoard)
            return Array.Empty<DisplayRow>();
        string filter = context.Config.GetString(FilterName);
        bool hasPlatform = filter.Contains(Any, StringComparison.Ordinal);
        BoardLayout layout = Lay(context.Config, space, hasPlatform);
        var rows = new List<DisplayRow>(space.Rows);
        foreach (Departure departure in Railway.Server.Trains.Timetable.Find(filter, space.Rows))
            rows.Add(new DisplayRow(layout, Describe(departure, hasPlatform ? filter : null)));
        if (rows.Count > 0)
            TrainAdvancements.DisplayBoard.AwardTo(context.Link);
        while (rows.Count < space.Rows)
            rows.Add(new DisplayRow(layout, Blank, Nothing, Blank, Blank, Blank));
        return rows;
    }

    private static string[] Describe(Departure departure, string filter)
    {
        (string minutes, string time) = DescribeTime(departure.Ticks);
        string platform = filter == null ? Blank : FindPlatform(departure.Station, filter);
        return new[] { minutes, time, departure.Train.ShownName, departure.Title, platform };
    }

    private static (string Minutes, string Time) DescribeTime(int ticks)
    {
        if (ticks is Departure.Unknown or >= FarthestTicks)
            return (Blank, Vague);
        if (ticks < Departure.Imminent)
            return (Blank, Translate(Keys + "now"));
        int seconds = (ticks / Second + SecondStep - 1) / SecondStep * SecondStep;
        return seconds >= Minute
            ? (Print(seconds / Minute), Translate(Keys + "minutes"))
            : (Blank, Translate(Keys + "seconds", Print(seconds)));
    }

    private static string FindPlatform(string station, string filter)
    {
        foreach (string part in filter.Split(Any, StringSplitOptions.RemoveEmptyEntries))
            station = station.Replace(part, "", StringComparison.Ordinal);
        return station.Replace(Any, '?').Trim();
    }

    private static BoardLayout Lay(CompoundTag config, DisplaySpace space, bool hasPlatform)
    {
        int nameShare = config.GetInt(NameRoomName);
        int platform = hasPlatform ? config.GetInt(PlatformRoomName) : 0;
        int gaps = platform > 0 ? 3 : 2;
        int room = Math.Max(DisplayBoardBlockEntity.CountLetters(space.BoardWidth, gaps) - 1 - TimeLetters, 0);
        platform = Math.Min(platform, room);
        room -= platform;
        int name = room * nameShare / 100;
        int title = room - name;
        return new BoardLayout("StationSummary" + nameShare + "_" + platform,
            new BoardStyle(BoardStyle.Numeric, 1),
            new BoardStyle(BoardStyle.Instant, TimeLetters) { IsWhole = true, HasGap = true },
            new BoardStyle(BoardStyle.Alphabet, name) { HasGap = name > 0 },
            new BoardStyle(BoardStyle.Alphabet, title) { HasGap = title > 0 && platform > 0 },
            new BoardStyle(BoardStyle.Numeric, platform) { IsRightAligned = true });
    }

    private static string Print(int number) => number.ToString(CultureInfo.InvariantCulture);
}
