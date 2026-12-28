using System;
using ArcCreate.Notices;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Schedules.Settings;

internal class NumberSetting : SlidingSetting
{
    private readonly int _least;
    private readonly int _most;
    private readonly int _step;

    internal NumberSetting(string tagName, string titleKey, int least, int most, int value, int step = 1)
        : base(tagName, titleKey)
    {
        _least = least;
        _most = most;
        _step = step;
        Value = value;
    }

    internal string Suffix { get; init; } = string.Empty;
    internal int Value { get; private set; }
    internal override float Share => (Value - _least) / (float)(_most - _least);

    internal bool Set(int value)
    {
        value = Math.Clamp(value, _least, _most);
        bool isNew = value != Value;
        Value = value;
        return isNew;
    }

    internal override bool Move(int steps) => Set(Value + steps * _step);

    internal override bool MoveTo(float share)
    {
        return Set(_least + (int)MathF.Round(share * (_most - _least) / _step) * _step);
    }

    internal override string Print() => Phrase.Print(Value) + Suffix;

    internal override void Save(CompoundTag tag) => tag.PutInt(TagName, Value);

    internal override void Load(CompoundTag tag)
    {
        if (tag.Contains(TagName))
            Set(tag.GetInt(TagName));
    }
}
