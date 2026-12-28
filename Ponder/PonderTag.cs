using System.Collections.Generic;

namespace ArcCreate.Ponder;

internal sealed class PonderTag
{
    private const string KeyStart = "create.ponder.tag.";

    internal PonderTag(string name, string icon, params string[] items)
    {
        TitleKey = KeyStart + name;
        Icon = icon;
        Items = items;
    }

    internal string TitleKey { get; }
    internal string DescriptionKey => TitleKey + ".description";
    internal string Icon { get; }
    internal IReadOnlyList<string> Items { get; }
}
