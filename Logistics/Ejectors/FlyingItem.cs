using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Logistics.Ejectors;

internal sealed class FlyingItem
{
    private const string StackTag = "Item";
    private const string TimeTag = "Time";

    internal FlyingItem(ItemInstance stack)
    {
        Stack = stack;
    }

    internal ItemInstance Stack { get; }
    internal int Time { get; private set; }

    internal static FlyingItem Load(CompoundTag tag)
    {
        return new FlyingItem(new ItemInstance(tag.GetCompound(StackTag))) { Time = tag.GetInt(TimeTag) };
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.Put(StackTag, Stack.Save(new CompoundTag()));
        tag.PutInt(TimeTag, Time);
        return tag;
    }

    internal void Advance() => Time++;
}
