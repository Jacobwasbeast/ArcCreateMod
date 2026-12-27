using System;
using System.Collections.Generic;
using ArcCreate.Trains.Schedules.Settings;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Schedules;

internal abstract class SchedulePart
{
    protected const string Keys = "create.schedule.";
    internal const string IdTag = "Id";
    private const string DataTag = "Data";

    private readonly PartSetting[] _settings;

    protected SchedulePart(string name, params PartSetting[] settings)
    {
        Name = name;
        _settings = settings;
    }

    internal string Name { get; }
    internal IReadOnlyList<PartSetting> Settings => _settings;
    internal abstract ItemInstance Icon { get; }
    internal abstract string Summary { get; }
    internal virtual IReadOnlyList<string> Hints => Array.Empty<string>();

    internal CompoundTag Save()
    {
        var data = new CompoundTag();
        foreach (PartSetting setting in _settings)
            setting.Save(data);
        var tag = new CompoundTag();
        tag.PutString(IdTag, Name);
        tag.Put(DataTag, data);
        return tag;
    }

    internal void Load(CompoundTag tag)
    {
        CompoundTag data = tag.GetCompound(DataTag);
        foreach (PartSetting setting in _settings)
            setting.Load(data);
    }
}
