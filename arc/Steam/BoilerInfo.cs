using System;
using System.Globalization;
using ArcCreate.Equipment.Goggles.Info;
using ArcCreate.Kinetics;
using ConsolesForever.Util.Text;

namespace ArcCreate.Steam;

internal static class BoilerInfo
{
    internal const string KeyPrefix = "create.boiler.";
    private const char Bar = '|';
    private const int BarsPerGroup = 5;
    private const int SpeedPerLevel = 16;

    internal static string DescribeLevel(Boiler boiler)
    {
        if (boiler.RunsPassively)
            return L10N.GetString(KeyPrefix + "passive");
        return boiler.PowerLevel switch
        {
            0 => L10N.GetString(KeyPrefix + "idle"),
            Boiler.HighestLevel => L10N.GetString(KeyPrefix + "max_lvl"),
            _ => InfoLine.Fill(KeyPrefix + "lvl", boiler.PowerLevel.ToString(CultureInfo.InvariantCulture))
        };
    }

    internal static void Add(InfoText text, Boiler boiler)
    {
        text.Add().Tell(KeyPrefix + "status", InfoColour.White, "").Say(DescribeLevel(boiler), InfoColour.Green);
        int least = Math.Min(boiler.HeatLevel, Math.Min(boiler.WaterLevel, boiler.SizeLevel));
        int most = Math.Max(boiler.HeatLevel, Math.Max(boiler.WaterLevel, boiler.SizeLevel));
        AddBars(text, "size", boiler.SizeLevel, least, most);
        AddBars(text, "water", boiler.WaterLevel, least, most);
        AddBars(text, "heat", boiler.HeatLevel, least, most);
        if (boiler.Engines == 0)
            return;
        text.Separate();
        if (boiler.SizeLevel > 0 && boiler.WaterLevel == 0 && boiler.HeatLevel > 0)
            AddSupply(text, boiler);
        else
            AddPower(text, boiler);
    }

    private static void AddBars(InfoText text, string name, int level, int least, int most)
    {
        InfoLine line = text.Add(1).Tell(KeyPrefix + name, InfoColour.Grey)
            .Tell(KeyPrefix + name + "_dots", InfoColour.DarkGrey);
        Say(Math.Max(0, least - 1), InfoColour.DarkGreen);
        Say(least > 0 ? 1 : 0, InfoColour.Green);
        Say(level - least, InfoColour.DarkGreen);
        Say(most - level, InfoColour.DarkRed);
        Say(Math.Min(Boiler.HighestLevel - most, (most / BarsPerGroup + 1) * BarsPerGroup - most),
            InfoColour.DarkGrey);

        void Say(int count, uint colour)
        {
            if (count > 0)
                line.Say(new string(Bar, count), colour);
        }
    }

    private static void AddSupply(InfoText text, Boiler boiler)
    {
        text.Add().Tell(KeyPrefix + "water_input_rate", InfoColour.Grey);
        text.Add(1).Count(boiler.WaterSupply, InfoUnits.Fluid, InfoColour.Blue).Say(" / ", InfoColour.Grey)
            .Tell(KeyPrefix + "per_tick", InfoColour.DarkGrey,
                Boiler.WaterPerLevel.ToString(CultureInfo.InvariantCulture) + L10N.GetString(InfoUnits.Fluid));
    }

    private static void AddPower(InfoText text, Boiler boiler)
    {
        float power = boiler.Efficiency * SpeedPerLevel * Math.Max(boiler.PowerLevel, boiler.Engines) *
                      CreateSteam.EngineCapacity;
        text.Add().Tell(KineticInfo.CapacityKey, InfoColour.Grey);
        InfoLine line = text.Add(1).Count(power, InfoUnits.Stress, InfoColour.Aqua).Say(" ");
        if (boiler.Engines == 1)
            line.Tell(KeyPrefix + "via_one_engine", InfoColour.DarkGrey);
        else
            line.Tell(KeyPrefix + "via_engines", InfoColour.DarkGrey,
                boiler.Engines.ToString(CultureInfo.InvariantCulture));
    }
}
