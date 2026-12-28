using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Schedules.Settings;

internal abstract class PartSetting
{
    protected PartSetting(string tagName, string titleKey)
    {
        TagName = tagName;
        TitleKey = titleKey;
    }

    internal string TitleKey { get; }
    protected string TagName { get; }

    internal abstract void Save(CompoundTag tag);

    internal abstract void Load(CompoundTag tag);
}
