using System;
using System.Collections.Generic;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Text;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal abstract class DisplaySource
{
    protected const string KeyPrefix = "create.display_source.";
    private const int UsualRefreshTicks = 100;

    protected DisplaySource(string name)
    {
        Name = name;
    }

    internal string Name { get; }
    internal virtual string NameKey => KeyPrefix + Name;
    internal virtual int RefreshTicks => UsualRefreshTicks;
    internal virtual bool IsSingleLine => false;

    internal virtual IReadOnlyList<DisplayOption> GetOptions(DisplayContext context) => Array.Empty<DisplayOption>();

    internal virtual void Prepare(DisplayContext context, CompoundTag settings)
    {
        foreach (DisplayOption option in GetOptions(context))
            option.Copy(settings, settings);
    }

    internal abstract IReadOnlyList<DisplayRow> Read(DisplayContext context, DisplaySpace space);

    internal virtual void OnSignalReset(DisplayContext context)
    {
    }

    protected static string Translate(string key) => L10N.GetString(key);

    protected static string Translate(string key, string value)
    {
        return L10N.GetString(key).Replace("%1$s", value, StringComparison.Ordinal);
    }
}
