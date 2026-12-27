using System;
using System.Globalization;
using ConsolesForever.Nbt;

namespace ArcCreate.Redstone.DisplayLinks;

internal sealed class DisplayOption
{
    internal const int LongestText = 64;

    private readonly int _usual;

    internal DisplayOption(string name, string titleKey, params string[] choiceKeys)
    {
        Name = name;
        TitleKey = titleKey;
        ChoiceKeys = choiceKeys;
        Most = Math.Max(choiceKeys.Length - 1, 0);
    }

    internal DisplayOption(string name, string titleKey, int least, int most, int usual) : this(name, titleKey)
    {
        Least = least;
        Most = most;
        _usual = usual;
    }

    internal string Name { get; }
    internal string TitleKey { get; }
    internal string[] ChoiceKeys { get; }
    internal int Least { get; }
    internal int Most { get; }
    internal string Suffix { get; init; } = "";
    internal bool IsNumber => ChoiceKeys.Length == 0 && Most > Least;
    internal bool IsText => ChoiceKeys.Length == 0 && !IsNumber;

    internal string Print(int value) => value.ToString(CultureInfo.InvariantCulture) + Suffix;

    internal int Read(CompoundTag settings)
    {
        return settings.Contains(Name) ? Math.Clamp(settings.GetInt(Name), Least, Most) : _usual;
    }

    internal void Copy(CompoundTag from, CompoundTag to)
    {
        if (!IsText)
        {
            to.PutInt(Name, Read(from));
            return;
        }

        string text = from.GetString(Name);
        to.PutString(Name, text.Length > LongestText ? text.Substring(0, LongestText) : text);
    }
}
