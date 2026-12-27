using System;
using ConsolesForever.Nbt;

namespace ArcCreate.Redstone.DisplayLinks;

internal sealed class DisplayOption
{
    internal const int LongestText = 64;

    internal DisplayOption(string name, string titleKey, params string[] choiceKeys)
    {
        Name = name;
        TitleKey = titleKey;
        ChoiceKeys = choiceKeys;
    }

    internal string Name { get; }
    internal string TitleKey { get; }
    internal string[] ChoiceKeys { get; }
    internal bool IsText => ChoiceKeys.Length == 0;

    internal void Copy(CompoundTag from, CompoundTag to)
    {
        if (!IsText)
        {
            to.PutInt(Name, Math.Clamp(from.GetInt(Name), 0, ChoiceKeys.Length - 1));
            return;
        }

        string text = from.GetString(Name);
        to.PutString(Name, text.Length > LongestText ? text.Substring(0, LongestText) : text);
    }
}
