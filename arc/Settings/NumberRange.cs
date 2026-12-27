using System;

namespace ArcCreate.Settings;

internal sealed class NumberRange
{
    internal NumberRange(string nameKey, string unitKey, int highest)
    {
        NameKey = nameKey;
        UnitKey = unitKey;
        Highest = highest;
    }

    internal NumberRange(string nameKey, params NumberOption[] options)
    {
        NameKey = nameKey;
        Options = options;
        Lowest = 0;
        Highest = options.Length - 1;
    }

    internal string NameKey { get; }
    internal string UnitKey { get; }
    internal NumberOption[] Options { get; }
    internal int Lowest { get; init; } = 1;
    internal int Highest { get; }
    internal bool HasDirection { get; init; }

    internal int Clamp(int value)
    {
        int size = Math.Clamp(HasDirection ? Math.Abs(value) : value, Lowest, Highest);
        return HasDirection && value < 0 ? -size : size;
    }
}
