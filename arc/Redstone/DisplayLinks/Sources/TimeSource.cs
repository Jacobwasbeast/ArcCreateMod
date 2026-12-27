using System.Globalization;
using ArcCreate.Decoration.Clocks;
using ArcCreate.Timekeeping;
using ConsolesForever.Util.Math;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal sealed class TimeSource : LineSource
{
    internal const string NoTime = "--:--";

    private const string CycleName = "Cycle";
    private const int Noon = 12;
    private const int MinuteStep = 5;
    private const int LostHours = 70;
    private const int LeastLostHour = 24;
    private const int LostMinutes = 40;
    private const int LeastLostMinute = 60;

    internal TimeSource() : base("time_of_day",
        new DisplayOption(CycleName, KeyPrefix + "time.format", KeyPrefix + "time.12_hour",
            KeyPrefix + "time.24_hour"))
    {
    }

    protected override string ReadLine(DisplayContext context, DisplaySpace space)
    {
        if (context.SourceEntity is not CuckooClockBlockEntity clock || clock.Speed == 0.0f)
            return NoTime;
        (int hours, int minutes) = DayClock.Read(clock.Level);
        bool isHalfDay = context.Config.GetInt(CycleName) == 0;
        string suffix = isHalfDay
            ? " " + Translate("create.generic.daytime." + (hours >= Noon ? "pm" : "am"))
            : "";
        minutes -= minutes % MinuteStep;
        if (isHalfDay)
            hours = (hours + Noon - 1) % Noon + 1;
        if (!context.Level.Dimension.IsNaturalDimension())
        {
            Random random = context.Level.Random;
            hours = random.NextInt(LostHours) + LeastLostHour;
            minutes = random.NextInt(LostMinutes) + LeastLostMinute;
        }

        return hours.ToString(CultureInfo.InvariantCulture).PadLeft(2) + ":" +
               minutes.ToString("00", CultureInfo.InvariantCulture) + suffix;
    }

    protected override LineStyle GetStyle(DisplayContext context, string line) => LineStyle.Clock;
}
