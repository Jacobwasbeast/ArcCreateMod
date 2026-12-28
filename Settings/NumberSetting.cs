using ConsolesForever.Nbt;

namespace ArcCreate.Settings;

internal sealed class NumberSetting
{
    private const string ValueTag = "ScrollValue";

    internal NumberSetting(NumberRange range, int start)
    {
        Range = range;
        Value = start;
        Text = range.Write(start);
    }

    internal NumberRange Range { get; private set; }
    internal int Value { get; private set; }
    internal string Text { get; private set; }
    internal NumberOption Option => Range.Options?[Value];

    internal bool Set(int value)
    {
        int allowed = Range.Clamp(value);
        if (allowed == Value)
            return false;
        Value = allowed;
        Text = Range.Write(allowed);
        return true;
    }

    internal void Resize(NumberRange range)
    {
        int value = Value == Range.Word?.Value ? range.Word.Value : range.Clamp(Value);
        Range = range;
        Value = value;
        Text = range.Write(value);
    }

    internal void Load(CompoundTag tag)
    {
        if (tag.Contains(ValueTag))
            Set(tag.GetInt(ValueTag));
    }

    internal void Save(CompoundTag tag) => tag.PutInt(ValueTag, Value);
}
