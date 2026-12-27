using System;
using ArcCreate.Notices;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Schedules.Settings;
using ConsolesForever.Blocks;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Schedules.Conditions;

internal abstract class TimedCondition : WaitCondition
{
    private const string UnitKeys = "create.generic.unit.";
    private const string OneKeys = "create.generic.daytime.";
    private const int Longest = 120;
    private const int Usual = 5;
    private const int Seconds = 1;
    private const int Second = 20;
    private const int Minute = Second * 60;
    private const int ShownStep = 5;

    private static readonly int[] s_unitTicks = { 1, Second, Minute };
    private static readonly string[] s_unitMarks = { "t", "s", "min" };

    private readonly NumberSetting _length;
    private readonly ChoiceSetting _unit;

    protected TimedCondition(string name)
        : this(name, new NumberSetting("Value", "create.generic.duration", 0, Longest, Usual),
            new ChoiceSetting("TimeUnit", "create.generic.timeUnit", Seconds, UnitKeys + "ticks", UnitKeys + "seconds",
                UnitKeys + "minutes"))
    {
    }

    private TimedCondition(string name, NumberSetting length, ChoiceSetting unit) : base(name, length, unit)
    {
        _length = length;
        _unit = unit;
    }

    internal int Ticks => _length.Value * s_unitTicks[_unit.Index];
    internal override ItemInstance Icon => new(Blocks.Repeater);
    internal override string Summary => Phrase.Of(ConditionKeys + Name + "_short", _length.Print() +
        s_unitMarks[_unit.Index]);

    internal override string DescribeWait(Train train, CompoundTag progress)
    {
        int left = Math.Max(Ticks - CountTicks(train, progress), 0);
        bool isLong = left >= Minute;
        int count = isLong ? left / Minute : (left + ShownStep * Second - 1) / (ShownStep * Second) * ShownStep;
        string name = isLong ? "minute" : "second";
        string unit = count == 1 ? OneKeys + name : UnitKeys + name + "s";
        return Phrase.Of(ConditionKeys + Name + ".status", Phrase.Print(count) + " " + Phrase.Of(unit));
    }

    protected abstract int CountTicks(Train train, CompoundTag progress);
}
