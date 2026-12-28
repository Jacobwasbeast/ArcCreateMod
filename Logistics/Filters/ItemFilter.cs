using Arc.Api.Transfer;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Logistics.Filters;

internal sealed class ItemFilter
{
    private readonly string _tagName;
    private FilterTest _test = FilterTest.Of(ItemInstance.Empty);

    internal ItemFilter(string tagName)
    {
        _tagName = tagName;
    }

    internal ItemInstance Item { get; private set; } = ItemInstance.Empty;

    internal bool Accepts(ItemInstance stack) => _test.Accepts(stack, false);

    internal bool Accepts(FluidVariant fluid) => _test.Accepts(fluid, true);

    internal void Set(ItemInstance item)
    {
        ItemInstance filter = item.IsEmpty() ? ItemInstance.Empty : item.Copy();
        if (!filter.IsEmpty())
            filter.SetCount(1);
        Use(filter);
    }

    internal void Drop(Level level, BlockPos pos)
    {
        if (Item.GetItem() is FilterItem)
            Block.PopResource(level, pos, Item.Copy());
    }

    internal void Load(CompoundTag tag)
    {
        Use(tag.Contains(_tagName) ? new ItemInstance(tag.GetCompound(_tagName)) : ItemInstance.Empty);
    }

    internal void Save(CompoundTag tag)
    {
        if (!Item.IsEmpty())
            tag.Put(_tagName, Item.Save(new CompoundTag()));
    }

    private void Use(ItemInstance filter)
    {
        Item = filter;
        _test = FilterTest.Of(filter);
    }
}
