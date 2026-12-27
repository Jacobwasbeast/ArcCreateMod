using System.Collections.Generic;
using ConsolesForever.Nbt;

namespace ArcCreate.Worlds;

/// <summary>Keeps what players are sent about a block small enough for one message.</summary>
internal static class ClientTag
{
    private const string ItemTag = "id";
    private const string CountTag = "Count";
    private const string DetailTag = "tag";
    private const int Header = 8;
    private const int SmallDetail = 512;

    /// <summary>Drops the long details of the items inside, such as the text of books, when they don't fit.</summary>
    internal static CompoundTag Fit(CompoundTag tag)
    {
        if (Measure(tag) > PacketSize.Largest)
            Shorten(tag);
        return tag;
    }

    internal static int Measure(Tag tag)
    {
        switch (tag)
        {
            case CompoundTag compound:
                int size = Header;
                foreach (KeyValuePair<string, Tag> entry in compound.GetAllTagsMap())
                    size += Header + entry.Key.Length + Measure(entry.Value);
                return size;
            case ListTag list:
                int total = Header;
                for (int i = 0; i < list.Size(); i++)
                    total += Measure(list.Get(i));
                return total;
            case StringTag text:
                return Header + System.Text.Encoding.UTF8.GetByteCount(text.Data);
            case ByteArrayTag bytes:
                return Header + bytes.Data.Length;
            case IntArrayTag numbers:
                return Header + numbers.Data.Length * sizeof(int);
            default:
                return Header;
        }
    }

    private static void Shorten(Tag tag)
    {
        switch (tag)
        {
            case CompoundTag item when item.Contains(ItemTag) && item.Contains(CountTag):
                if (item.Contains(DetailTag) && Measure(item.Get(DetailTag)) > SmallDetail)
                    item.Remove(DetailTag);
                break;
            case CompoundTag compound:
                foreach (Tag inner in compound.GetAllTags())
                    Shorten(inner);
                break;
            case ListTag list:
                for (int i = 0; i < list.Size(); i++)
                    Shorten(list.Get(i));
                break;
        }
    }
}
