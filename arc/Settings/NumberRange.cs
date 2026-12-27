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

    internal string NameKey { get; }
    internal string UnitKey { get; }
    internal int Lowest { get; init; } = 1;
    internal int Highest { get; }
    internal bool HasDirection { get; init; }

    internal int Clamp(int value)
    {
        int size = Math.Clamp(HasDirection ? Math.Abs(value) : value, Lowest, Highest);
        return HasDirection && value < 0 ? -size : size;
    }
}
