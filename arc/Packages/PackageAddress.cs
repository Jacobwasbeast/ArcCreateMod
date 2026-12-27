using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Packages;

internal static class PackageAddress
{
    internal const int Longest = 25;
    internal const string Anything = "*";
    internal const string AddressTag = "Address";

    internal static string Read(ItemInstance box) => box.Tag?.GetString(AddressTag) ?? "";

    internal static void Write(ItemInstance box, string address)
    {
        CompoundTag tag = box.Tag ?? new CompoundTag();
        if (address.Length == 0)
            tag.Remove(AddressTag);
        else
            tag.PutString(AddressTag, address);
        box.SetTag(tag.IsEmpty() ? null : tag);
    }

    internal static bool Matches(ItemInstance box, string address) => Matches(Read(box), address);

    internal static bool Matches(string written, string address)
    {
        if (string.IsNullOrWhiteSpace(address))
            return string.IsNullOrWhiteSpace(written);
        return address == Anything || written == Anything || address == written ||
               AddressPattern.Matches(written, address) || AddressPattern.Matches(address, written);
    }
}
