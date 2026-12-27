using System;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Text;

namespace ArcCreate.Trains.Schedules.Settings;

internal sealed class ChoiceSetting : SlidingSetting
{
    private readonly string[] _keys;

    internal ChoiceSetting(string tagName, string titleKey, int index, params string[] keys) : base(tagName, titleKey)
    {
        _keys = keys;
        Index = index;
    }

    internal int Index { get; private set; }
    internal string Key => _keys[Index];
    internal override float Share => Index / (_keys.Length - 1.0f);

    internal override string Print() => L10N.GetString(Key);

    internal override bool Move(int steps) => Set(Index + steps);

    internal override bool MoveTo(float share) => Set((int)MathF.Round(share * (_keys.Length - 1)));

    internal override void Save(CompoundTag tag) => tag.PutInt(TagName, Index);

    internal override void Load(CompoundTag tag)
    {
        if (tag.Contains(TagName))
            Set(tag.GetInt(TagName));
    }

    private bool Set(int index)
    {
        index = Math.Clamp(index, 0, _keys.Length - 1);
        bool isNew = index != Index;
        Index = index;
        return isNew;
    }
}
