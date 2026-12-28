using System.Collections.Generic;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Math;

namespace ArcCreate.Packages;

internal static class PackageContents
{
    internal const int Slots = 9;
    private const string ItemsTag = "Items";
    private const string SlotTag = "Slot";
    private const int CompoundTagType = 10;

    internal static bool HasAny(ItemInstance box) => box.Tag?.Contains(ItemsTag) == true;

    internal static List<ItemInstance> Read(ItemInstance box)
    {
        var contents = new List<ItemInstance>();
        if (box.Tag is not { } tag)
            return contents;
        ListTag items = tag.GetList(ItemsTag, CompoundTagType);
        for (int i = 0; i < items.Size(); i++)
        {
            var stack = new ItemInstance(items.GetCompound(i));
            if (!stack.IsEmpty())
                contents.Add(stack);
        }

        return contents;
    }

    internal static ItemInstance Pack(IReadOnlyList<ItemInstance> stacks, Random random)
    {
        ItemInstance box = PackageStyles.PickBox(random);
        var items = new ListTag();
        for (int i = 0; i < stacks.Count && i < Slots; i++)
        {
            CompoundTag item = stacks[i].Save(new CompoundTag());
            item.PutByte(SlotTag, (byte)i);
            items.Add(item);
        }

        var tag = new CompoundTag();
        tag.Put(ItemsTag, items);
        box.SetTag(tag);
        return box;
    }

    internal static int Count(ItemInstance box, ItemInstance kind)
    {
        int count = 0;
        foreach (ItemInstance stack in Read(box))
            if (stack.SameItem(kind) && ItemInstance.TagMatches(stack, kind))
                count += stack.GetCount();
        return count;
    }
}
