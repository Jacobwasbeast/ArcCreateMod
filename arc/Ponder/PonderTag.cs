using System.Collections.Generic;

namespace ArcCreate.Ponder;

internal sealed class PonderTag
{
    internal PonderTag(string name, string icon, bool isListed)
    {
        Name = name;
        Icon = icon;
        IsListed = isListed;
    }

    internal string Name { get; }
    internal string Icon { get; }
    internal bool IsListed { get; }
    internal List<string> Items { get; } = new();
    internal string TitleKey => "create.ponder.tag." + Name;
    internal string DescriptionKey => TitleKey + ".description";
}
