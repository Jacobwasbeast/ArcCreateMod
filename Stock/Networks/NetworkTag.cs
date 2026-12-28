using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Stock.Networks;

internal static class NetworkTag
{
    internal const string Name = "Freq";
    internal const long None = 0L;

    internal static long Read(ItemInstance stack)
    {
        return stack.GetTagElement(BlockItem.BlockEntityTag) is CompoundTag tag ? tag.GetLong(Name) : None;
    }

    internal static void Write(ItemInstance stack, long network)
    {
        ((CompoundTag)stack.GetOrCreateTagElement(BlockItem.BlockEntityTag)).PutLong(Name, network);
    }

    internal static void Clear(ItemInstance stack)
    {
        if (stack.Tag == null)
            return;
        CompoundTag tag = stack.Tag.Copy();
        tag.Remove(BlockItem.BlockEntityTag);
        stack.SetTag(tag.IsEmpty() ? null : tag);
    }
}
