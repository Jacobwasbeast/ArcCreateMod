using ArcCreate.Packages.Orders;
using ConsolesForever.Nbt;

namespace ArcCreate.Stock.Networks;

internal sealed class Promise
{
    private const string AgeTag = "ticks_existed";
    private const string ItemTag = "promised_stack";

    internal Promise(CountedItem item, int age = 0)
    {
        Item = item;
        Age = age;
    }

    internal CountedItem Item { get; }
    internal int Age { get; private set; }

    internal static Promise Load(CompoundTag tag)
    {
        return new Promise(CountedItem.Load(tag.GetCompound(ItemTag)), tag.GetInt(AgeTag));
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutInt(AgeTag, Age);
        tag.Put(ItemTag, Item.Save());
        return tag;
    }

    internal void Tick() => Age++;
}
