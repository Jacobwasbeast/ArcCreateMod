using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Schedules.Settings;

internal sealed class TextSetting : PartSetting
{
    private string _text = string.Empty;

    internal TextSetting(string tagName, string titleKey, int longest) : base(tagName, titleKey)
    {
        Longest = longest;
    }

    internal int Longest { get; }

    internal string Text
    {
        get => _text;
        set => _text = value.Length > Longest ? value[..Longest] : value;
    }

    internal override void Save(CompoundTag tag) => tag.PutString(TagName, _text);

    internal override void Load(CompoundTag tag) => Text = tag.GetString(TagName);
}
