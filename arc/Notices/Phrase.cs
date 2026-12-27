using System;
using System.Globalization;
using ConsolesForever.Util.Text;

namespace ArcCreate.Notices;

internal static class Phrase
{
    internal static string Of(string key, params string[] arguments)
    {
        string text = L10N.GetString(key);
        for (int i = 0; i < arguments.Length; i++)
            text = text.Replace("%" + (i + 1).ToString(CultureInfo.InvariantCulture) + "$s", arguments[i],
                StringComparison.Ordinal);
        return text;
    }

    internal static string Print(int number) => number.ToString(CultureInfo.InvariantCulture);
}
