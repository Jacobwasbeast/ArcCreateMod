using ArcCreate.Logistics.Filters;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;
using ConsolesForever.Util;

namespace ArcCreate.Equipment.Blueprints;

internal sealed class BlueprintSection
{
    internal const int GridSize = 9;
    internal const int DisplaySlot = 9;
    internal const int SecondarySlot = 10;
    internal const int SlotCount = 11;
    private const string InferredTag = "InferredIcon";

    private readonly FilterTest[] _tests = new FilterTest[GridSize];

    internal NonNullList<ItemInstance> Items { get; } =
        NonNullList<ItemInstance>.WithSize(SlotCount, ItemInstance.Empty);

    internal bool IsInferred { get; set; }
    internal ItemInstance Display => Items.OpIndex(DisplaySlot);
    internal ItemInstance SecondaryDisplay => Items.OpIndex(SecondarySlot);

    internal bool HasIngredients
    {
        get
        {
            for (uint slot = 0; slot < GridSize; slot++)
                if (!Items.OpIndex(slot).IsEmpty())
                    return true;
            return false;
        }
    }

    internal static BlueprintSection Load(CompoundTag tag)
    {
        var section = new BlueprintSection { IsInferred = tag.GetBoolean(InferredTag) };
        ContainerHelper.LoadAllItems(tag, section.Items);
        return section;
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        ContainerHelper.SaveAllItems(tag, Items, false);
        tag.PutBoolean(InferredTag, IsInferred);
        return tag;
    }

    internal bool Asks(int slot) => !Items.OpIndex((uint)slot).IsEmpty();

    internal bool Accepts(int slot, ItemInstance stack)
    {
        return (_tests[slot] ??= FilterTest.Of(Items.OpIndex((uint)slot))).Accepts(stack, false);
    }
}
