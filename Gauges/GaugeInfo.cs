using System;
using System.Globalization;
using ArcCreate.Equipment.Goggles.Info;
using ArcCreate.Kinetics;

namespace ArcCreate.Gauges;

internal static class GaugeInfo
{
    private const int Bars = 3;
    private const char Filled = '\u2588';
    private const char Empty = '\u2592';
    private const float Percent = 100.0f;

    internal static void Add(InfoText text, SpeedometerBlockEntity gauge)
    {
        SpeedLevel level = SpeedLevel.Of(gauge.Speed);
        uint colour = gauge.Overstressed ? InfoColour.DarkGrey : level.TextColour;
        AddTitle(text, "create.gui.speedometer.title");
        text.Add().Say(MakeBar(level.Bars), colour).Tell(level.NameKey, colour).Say(" (", colour)
            .Count(Math.Abs(gauge.Speed), InfoUnits.Speed, colour).Say(")", colour);
    }

    internal static void Add(InfoText text, StressometerBlockEntity gauge)
    {
        AddTitle(text, "create.gui.stressometer.title");
        if (gauge.TheoreticalSpeed == 0.0f)
        {
            text.Add().Say(MakeBar(0), InfoColour.DarkGrey)
                .Tell("create.gui.stressometer.no_rotation", InfoColour.DarkGrey);
            return;
        }

        float share = gauge.Stress / (gauge.Capacity == 0.0f ? 1.0f : gauge.Capacity);
        StressLevel level = StressLevel.Of(share);
        text.Add().Say(MakeBar(level.Bars), level.TextColour).Tell(level.NameKey, level.TextColour)
            .Say(" (" + ((int)(share * Percent)).ToString(CultureInfo.InvariantCulture) + "%)", level.TextColour);
        text.Add().Tell("create.gui.stressometer.capacity", InfoColour.Grey);
        InfoLine room = text.Add(1).Count(gauge.Capacity - gauge.Stress, InfoUnits.Stress, level.TextColour);
        if (gauge.Stress != 0.0f)
            room.Say(" / ", InfoColour.Grey).Count(gauge.Capacity, InfoUnits.Stress, InfoColour.DarkGrey);
    }

    private static void AddTitle(InfoText text, string key)
    {
        text.Add().Tell("create.gui.gauge.info_header");
        text.Add().Tell(key, InfoColour.Grey);
    }

    private static string MakeBar(int filled)
    {
        return new string(Filled, filled) + new string(Empty, Bars - filled) + " ";
    }
}
