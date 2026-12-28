using System;
using System.Collections.Generic;
using Arc.Api.Networking;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;

namespace ArcCreate.Packages.Orders;

internal sealed class CountedItem
{
    internal const int Endless = 1_000_000_000;
    private const string ItemTag = "item_stack";
    private const string CountTag = "count";
    private const int CompoundTagType = 10;

    internal CountedItem(ItemInstance stack, int count)
    {
        Stack = stack;
        Count = count;
    }

    internal ItemInstance Stack { get; }
    internal int Count { get; set; }
    internal bool IsEndless => Count >= Endless;

    internal static CountedItem Load(CompoundTag tag)
    {
        return new CountedItem(tag.Contains(ItemTag) ? new ItemInstance(tag.GetCompound(ItemTag)) : ItemInstance.Empty,
            tag.GetInt(CountTag));
    }

    internal static CountedItem Read(PacketByteBuf buffer) => new(buffer.ReadItemStack(), buffer.ReadVarInt());

    internal static List<CountedItem> LoadAll(CompoundTag tag, string name)
    {
        ListTag list = tag.GetList(name, CompoundTagType);
        var items = new List<CountedItem>(list.Size());
        for (int i = 0; i < list.Size(); i++)
            items.Add(Load(list.GetCompound(i)));
        return items;
    }

    internal static ListTag SaveAll(IReadOnlyList<CountedItem> items)
    {
        var list = new ListTag();
        foreach (CountedItem item in items)
            list.Add(item.Save());
        return list;
    }

    internal static List<CountedItem> ReadAll(PacketByteBuf buffer, int most)
    {
        int count = Math.Min(buffer.ReadVarInt(), most);
        var items = new List<CountedItem>(count);
        for (int i = 0; i < count; i++)
            items.Add(Read(buffer));
        return items;
    }

    internal static void WriteAll(PacketByteBuf buffer, IReadOnlyList<CountedItem> items)
    {
        buffer.WriteVarInt(items.Count);
        foreach (CountedItem item in items)
            item.Write(buffer);
    }

    internal bool Is(ItemInstance stack)
    {
        return Stack.IsEmpty() ? stack.IsEmpty() : !stack.IsEmpty() && SimpleContainer.IsSameItem(Stack, stack);
    }

    internal ItemInstance ToStack(int count)
    {
        ItemInstance stack = Stack.Copy();
        stack.SetCount(count);
        return stack;
    }

    internal CountedItem Copy() => new(Stack, Count);

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        if (!Stack.IsEmpty())
            tag.Put(ItemTag, Stack.Save(new CompoundTag()));
        tag.PutInt(CountTag, Count);
        return tag;
    }

    internal void Write(PacketByteBuf buffer) => buffer.WriteItemStack(Stack).WriteVarInt(Count);
}
