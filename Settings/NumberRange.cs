using System;
using System.Globalization;
using ArcCreate.Settings.Server;

namespace ArcCreate.Settings;

internal sealed class NumberRange
{
    private readonly int _highest;
    private readonly ServerNumber _highestAllowed;

    internal NumberRange(string nameKey, string unitKey, int highest)
    {
        NameKey = nameKey;
        UnitKey = unitKey;
        _highest = highest;
    }

    internal NumberRange(string nameKey, string unitKey, ServerNumber highest) : this(nameKey, unitKey, highest.Value)
    {
        _highestAllowed = highest;
    }

    internal NumberRange(string nameKey, params NumberOption[] options)
    {
        NameKey = nameKey;
        Options = options;
        CopyKey = options[0].NameKey;
        Lowest = 0;
        _highest = options.Length - 1;
    }

    internal NumberRange(string nameKey, int stepsPerUnit, params NumberUnit[] units)
    {
        NameKey = nameKey;
        StepsPerUnit = stepsPerUnit;
        Units = units;
        _highest = stepsPerUnit * units[^1].Size;
    }

    internal string NameKey { get; }
    internal string UnitKey { get; }
    internal NumberOption[] Options { get; }
    internal NumberUnit[] Units { get; }
    internal int StepsPerUnit { get; }
    internal int Lowest { get; init; } = 1;
    internal int Highest => _highestAllowed?.Value ?? _highest;
    internal NumberSides Sides { get; init; }
    internal string CopyKey { get; init; } = CopyKeys.Number;
    internal NumberWord Word { get; init; }
    internal int? Ink { get; init; }

    internal int Clamp(int value)
    {
        int size = Math.Clamp(Sides != null ? Math.Abs(value) : value, Lowest, Highest);
        return Sides != null && value < 0 ? -size : size;
    }

    internal int FindUnit(int value)
    {
        int unit = Units.Length - 1;
        while (unit > 0 && value <= StepsPerUnit * Units[unit - 1].Size)
            unit--;
        return unit;
    }

    internal string Write(int value)
    {
        if (value == Word?.Value)
            return Word.Text;
        if (Units == null)
            return Math.Abs(value).ToString(CultureInfo.InvariantCulture);
        NumberUnit unit = Units[FindUnit(value + 1)];
        return (value / unit.Size).ToString(CultureInfo.InvariantCulture) + unit.Suffix;
    }
}
