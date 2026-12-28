using System;
using System.Globalization;
using ArcCreate.Notices;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Schedules.Settings;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Server;

namespace ArcCreate.Trains.Schedules.Conditions;

internal sealed class ClockCondition : WaitCondition
{
    private const string TimeKeys = ConditionKeys + "time_of_day.";
    private const string RepeatKeys = TimeKeys + "rotation.";
    private const string DaytimeKeys = "create.generic.daytime.";
    private const int Window = 40;
    private const int Day = 24000;
    private const int Hour = 1000;
    private const int HoursInDay = 24;
    private const int MinutesInHour = 60;
    private const int Dawn = 6;
    private const int UsualHour = 8;
    private const int UsualRepeat = 5;

    private static readonly int[] s_repeats = { Day, 12000, 6000, 4000, 3000, 2000, Hour, 750, 500, 250 };

    private readonly NumberSetting _hour;
    private readonly NumberSetting _minute;
    private readonly ChoiceSetting _repeat;

    internal ClockCondition()
        : this(new NumberSetting("Hour", DaytimeKeys + "hour", 0, HoursInDay - 1, UsualHour),
            new NumberSetting("Minute", DaytimeKeys + "minute", 0, MinutesInHour - 1, 0),
            new ChoiceSetting("Rotation", TimeKeys + "rotation", UsualRepeat, RepeatKeys + "every_24",
                RepeatKeys + "every_12", RepeatKeys + "every_6", RepeatKeys + "every_4", RepeatKeys + "every_3",
                RepeatKeys + "every_2", RepeatKeys + "every_1", RepeatKeys + "every_0_45", RepeatKeys + "every_0_30",
                RepeatKeys + "every_0_15"))
    {
    }

    private ClockCondition(NumberSetting hour, NumberSetting minute, ChoiceSetting repeat)
        : base("time_of_day", hour, minute, repeat)
    {
        _hour = hour;
        _minute = minute;
        _repeat = repeat;
    }

    internal override ItemInstance Icon => new(Items.Clock);
    internal override string Summary => Print(_hour.Value, _minute.Value);
    private int Repeat => s_repeats[_repeat.Index];

    internal override bool IsMet(Train train, CompoundTag progress)
    {
        int late = (int)(GetTime() % Repeat) - GetTarget();
        return late is >= 0 and <= Window;
    }

    internal override string DescribeWait(Train train, CompoundTag progress)
    {
        long now = GetTime();
        int left = GetTarget() - (int)(now % Repeat);
        int departure = (int)((now + (left < 0 ? left + Repeat : left)) % Day);
        return Phrase.Of(TimeKeys + "status") + Print((departure / Hour + Dawn) % HoursInDay,
            departure % Hour * MinutesInHour / Hour);
    }

    private static long GetTime() => MinecraftServer.Instance.GetLevel(0).GetDayTime();

    private static string Print(int hour, int minute)
    {
        int half = HoursInDay / 2;
        int shown = hour % half == 0 ? half : hour % half;
        return Phrase.Of(TimeKeys + "digital_format", Phrase.Print(shown), Phrase.Print(hour),
            minute.ToString("00", CultureInfo.InvariantCulture), Phrase.Of(DaytimeKeys + (hour >= half ? "pm" : "am")));
    }

    private int GetTarget()
    {
        int sinceDawn = (_hour.Value + HoursInDay - Dawn) % HoursInDay * Hour;
        return (sinceDawn + (int)Math.Ceiling(_minute.Value / (double)MinutesInHour * Hour)) % Repeat;
    }
}
