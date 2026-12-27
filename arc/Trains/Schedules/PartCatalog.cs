using System;
using System.Collections.Generic;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Schedules;

internal sealed class PartCatalog
{
    private readonly string _titlePrefix;
    private readonly List<Func<SchedulePart>> _makers = new();
    private readonly List<string> _names = new();

    internal PartCatalog(string titlePrefix)
    {
        _titlePrefix = titlePrefix;
    }

    internal int Count => _makers.Count;

    internal void Add(Func<SchedulePart> make)
    {
        _makers.Add(make);
        _names.Add(make().Name);
    }

    internal SchedulePart Make(int index) => _makers[index]();

    internal int IndexOf(SchedulePart part) => _names.IndexOf(part.Name);

    internal string GetTitleKey(int index) => _titlePrefix + _names[index];

    internal SchedulePart Load(CompoundTag tag)
    {
        int index = _names.IndexOf(tag.GetString(SchedulePart.IdTag));
        if (index < 0)
            return null;
        SchedulePart part = _makers[index]();
        part.Load(tag);
        return part;
    }
}
