using System;
using System.Collections.Generic;
using System.Globalization;
using ArcCreate.Decoration.Displays;
using ArcCreate.Fluids.Tanks;
using ArcCreate.Steam;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal sealed class BoilerSource : DisplaySource
{
    private const string BoilerPrefix = "create.boiler.";
    private const string LayoutKey = "Boiler";
    private const int FullRows = 4;
    private const int WideLetter = 9;
    private const int Letter = 7;
    private const int HighestLevel = 18;
    private const int LeastLabelRoom = 6;
    private const char Reached = '\u2588';
    private const char Spare = '\u2592';
    private const char Missing = '\u2591';

    internal BoilerSource() : base("boiler_status")
    {
    }

    internal override IReadOnlyList<DisplayRow> Read(DisplayContext context, DisplaySpace space)
    {
        if ((context.SourceEntity as TankBlockEntity)?.Controller is not { } tank)
            return Array.Empty<DisplayRow>();
        Boiler boiler = tank.Boiler;
        int least = Math.Min(boiler.HeatLevel, Math.Min(boiler.WaterLevel, boiler.SizeLevel));
        int most = Math.Max(boiler.HeatLevel, Math.Max(boiler.WaterLevel, boiler.SizeLevel));
        if (space.Rows < FullRows || space.IsBoard &&
            space.Columns * Letter < LeastLabelRoom * Letter + most * WideLetter)
            return Refuse(space);
        string status = Describe(boiler);
        if (!space.IsBoard)
            return new[]
            {
                new DisplayRow(null, Translate(BoilerPrefix + "status_short", status)),
                Print("size", boiler.SizeLevel), Print("water", boiler.WaterLevel), Print("heat", boiler.HeatLevel)
            };
        int labelRoom = Math.Max(Label("water").Length, Math.Max(Label("size").Length, Label("heat").Length));
        var layout = new BoardLayout(LayoutKey,
            new BoardStyle(BoardStyle.Alphabet, labelRoom) { HasGap = true },
            new BoardStyle(BoardStyle.Instant, Math.Max(space.GappedColumns - labelRoom, 0)) { IsWide = true });
        return new[]
        {
            new DisplayRow(null, Translate(BoilerPrefix + "status", status)),
            Lay("size", boiler.SizeLevel), Lay("water", boiler.WaterLevel), Lay("heat", boiler.HeatLevel)
        };

        DisplayRow Lay(string name, int level)
        {
            return new DisplayRow(layout, Label(name).PadLeft(labelRoom),
                new string(Reached, least) + new string(Spare, level - least) + new string(Missing, most - level));
        }
    }

    private static string Label(string name) => Translate(BoilerPrefix + name);

    private static DisplayRow Print(string name, int level)
    {
        return new DisplayRow(null, Label(name), Translate(BoilerPrefix + name + "_dots"),
            level.ToString(CultureInfo.InvariantCulture));
    }

    private static string Describe(Boiler boiler)
    {
        if (boiler.RunsPassively)
            return Translate(BoilerPrefix + "passive");
        return boiler.PowerLevel switch
        {
            0 => Translate(BoilerPrefix + "idle"),
            HighestLevel => Translate(BoilerPrefix + "max_lvl"),
            _ => Translate(BoilerPrefix + "lvl", boiler.PowerLevel.ToString(CultureInfo.InvariantCulture))
        };
    }

    private static IReadOnlyList<DisplayRow> Refuse(DisplaySpace space)
    {
        string problem = Translate(KeyPrefix + "boiler.not_enough_space");
        string subject = Translate(KeyPrefix + "boiler.for_boiler_status");
        return space.Rows < 2
            ? new[] { new DisplayRow(null, problem, subject) }
            : new[] { new DisplayRow(null, problem), new DisplayRow(null, subject) };
    }
}
