using System;
using System.Globalization;
using ConsolesForever.Nbt;

namespace ArcCreate.Settings;

internal sealed class NumberSetting
{
    private const string ValueTag = "ScrollValue";

    internal NumberSetting(NumberRange range, int start)
    {
        Range = range;
        Value = start;
        Text = Write(start);
    }

    internal NumberRange Range { get; }
    internal int Value { get; private set; }
    internal string Text { get; private set; }
    internal NumberOption Option => Range.Options?[Value];

    internal bool Set(int value)
    {
        int allowed = Range.Clamp(value);
        if (allowed == Value)
            return false;
        Value = allowed;
        Text = Write(allowed);
        return true;
    }

    internal void Load(CompoundTag tag)
    {
        if (tag.Contains(ValueTag))
            Set(tag.GetInt(ValueTag));
    }

    internal void Save(CompoundTag tag) => tag.PutInt(ValueTag, Value);

    private static string Write(int value) => Math.Abs(value).ToString(CultureInfo.InvariantCulture);
}
