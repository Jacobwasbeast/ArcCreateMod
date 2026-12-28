using ArcCreate.Logistics.Filters;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Schedules.Settings;

internal sealed class ItemSetting : PartSetting
{
    internal ItemSetting(string tagName, string titleKey) : base(tagName, titleKey)
    {
        Filter = new ItemFilter(tagName);
    }

    internal ItemFilter Filter { get; }
    internal ItemInstance Item => Filter.Item;

    internal override void Save(CompoundTag tag) => Filter.Save(tag);

    internal override void Load(CompoundTag tag) => Filter.Load(tag);
}
