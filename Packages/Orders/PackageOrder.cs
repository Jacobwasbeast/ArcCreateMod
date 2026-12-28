using System;
using System.Collections.Generic;
using Arc.Api.Networking;
using ConsolesForever.Nbt;

namespace ArcCreate.Packages.Orders;

internal sealed class PackageOrder
{
    internal const int MostKinds = 256;
    private const int MostCrafts = 64;
    private const int PatternSize = 9;
    private const string StacksTag = "ordered_stacks";
    private const string CraftsTag = "ordered_crafts";
    private const string PatternTag = "pattern";
    private const string CountTag = "count";
    private const int CompoundTagType = 10;

    internal PackageOrder(IReadOnlyList<CountedItem> stacks, IReadOnlyList<CraftOrder> crafts)
    {
        Stacks = stacks;
        Crafts = crafts;
    }

    internal static PackageOrder Empty { get; } = new(Array.Empty<CountedItem>(), Array.Empty<CraftOrder>());

    internal IReadOnlyList<CountedItem> Stacks { get; }
    internal IReadOnlyList<CraftOrder> Crafts { get; }
    internal bool IsEmpty => Stacks.Count == 0;
    internal IReadOnlyList<CountedItem> Pattern => Crafts.Count == 1 ? Crafts[0].Pattern : null;

    internal static PackageOrder OfItems(IReadOnlyList<CountedItem> stacks) => new(stacks, Array.Empty<CraftOrder>());

    internal static PackageOrder OfPattern(IReadOnlyList<CountedItem> pattern)
    {
        return new PackageOrder(Array.Empty<CountedItem>(), new[] { new CraftOrder(pattern, 1) });
    }

    internal static PackageOrder Load(CompoundTag tag)
    {
        ListTag list = tag.GetList(CraftsTag, CompoundTagType);
        var crafts = new List<CraftOrder>(list.Size());
        for (int i = 0; i < list.Size(); i++)
        {
            CompoundTag craft = list.GetCompound(i);
            crafts.Add(new CraftOrder(CountedItem.LoadAll(craft, PatternTag), craft.GetInt(CountTag)));
        }

        return new PackageOrder(CountedItem.LoadAll(tag, StacksTag), crafts);
    }

    internal static PackageOrder Read(PacketByteBuf buffer)
    {
        List<CountedItem> stacks = CountedItem.ReadAll(buffer, MostKinds);
        int count = Math.Min(buffer.ReadVarInt(), MostCrafts);
        var crafts = new List<CraftOrder>(count);
        for (int i = 0; i < count; i++)
            crafts.Add(new CraftOrder(CountedItem.ReadAll(buffer, PatternSize), buffer.ReadVarInt()));
        return new PackageOrder(stacks, crafts);
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        if (Stacks.Count > 0)
            tag.Put(StacksTag, CountedItem.SaveAll(Stacks));
        if (Crafts.Count == 0)
            return tag;
        var list = new ListTag();
        foreach (CraftOrder craft in Crafts)
        {
            var entry = new CompoundTag();
            entry.Put(PatternTag, CountedItem.SaveAll(craft.Pattern));
            entry.PutInt(CountTag, craft.Count);
            list.Add(entry);
        }

        tag.Put(CraftsTag, list);
        return tag;
    }

    internal void Write(PacketByteBuf buffer)
    {
        CountedItem.WriteAll(buffer, Stacks);
        buffer.WriteVarInt(Crafts.Count);
        foreach (CraftOrder craft in Crafts)
        {
            CountedItem.WriteAll(buffer, craft.Pattern);
            buffer.WriteVarInt(craft.Count);
        }
    }

    internal bool IsOnlyCrafts()
    {
        if (Crafts.Count == 0)
            return false;
        var stacks = new ItemSummary();
        foreach (CountedItem item in Stacks)
            stacks.Add(item.Stack, item.Count);
        var used = new ItemSummary();
        foreach (CraftOrder craft in Crafts)
            foreach (CountedItem item in craft.Pattern)
                used.Add(item.Stack, item.Count * craft.Count);
        if (stacks.All.Count != used.All.Count)
            return false;
        foreach (CountedItem item in stacks.All)
            if (used.CountOf(item.Stack) != item.Count)
                return false;
        return true;
    }
}
