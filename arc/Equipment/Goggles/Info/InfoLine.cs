using System;
using System.Collections.Generic;
using System.Globalization;
using ConsolesForever.Util.Text;

namespace ArcCreate.Equipment.Goggles.Info;

internal sealed class InfoLine
{
    private const string NumberFormat = "#,##0.##";

    internal List<InfoSpan> Spans { get; } = new();
    internal int Indent { get; private set; }
    internal bool Wraps { get; private set; }

    internal void Reset(int indent, bool wraps)
    {
        Spans.Clear();
        Indent = indent;
        Wraps = wraps;
    }

    internal InfoLine Say(string text, uint colour = InfoColour.White)
    {
        Spans.Add(new InfoSpan(text, colour));
        return this;
    }

    internal InfoLine Tell(string key, uint colour = InfoColour.White) => Say(L10N.GetString(key), colour);

    internal InfoLine Tell(string key, uint colour, params string[] arguments) => Say(Fill(key, arguments), colour);

    internal InfoLine Count(double number, string unit, uint colour)
    {
        return Say(number.ToString(NumberFormat, CultureInfo.InvariantCulture) + L10N.GetString(unit), colour);
    }

    internal static string Fill(string key, params string[] arguments)
    {
        string text = L10N.GetString(key);
        for (int i = 0; i < arguments.Length; i++)
            text = text.Replace("%" + (i + 1).ToString(CultureInfo.InvariantCulture) + "$s", arguments[i],
                StringComparison.Ordinal);
        return text;
    }
}
