using Arc.Api.Recipes;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Logistics.Filters;

internal sealed class FilterCopyRecipe : SpecialCraftingRecipe
{
    public override bool Matches(CraftingContainer grid, Level level) => !Assemble(grid).IsEmpty();

    public override ItemInstance Assemble(CraftingContainer grid)
    {
        ItemInstance original = ItemInstance.Empty;
        int blanks = 0;
        for (uint slot = 0; slot < grid.GetContainerSize(); slot++)
        {
            ItemInstance stack = grid.GetItem(slot);
            if (stack.IsEmpty())
                continue;
            if (stack.GetItem() is not FilterItem item)
                return ItemInstance.Empty;
            if (!item.IsSet(stack))
                blanks++;
            else if (original.IsEmpty())
                original = stack;
            else
                return ItemInstance.Empty;
        }

        return original.IsEmpty() || blanks == 0 || !MatchesAll(grid, original.GetItem())
            ? ItemInstance.Empty
            : Copy(original, blanks + 1);
    }

    private static bool MatchesAll(CraftingContainer grid, Item item)
    {
        for (uint slot = 0; slot < grid.GetContainerSize(); slot++)
            if (!grid.GetItem(slot).IsEmpty() && grid.GetItem(slot).GetItem() != item)
                return false;
        return true;
    }

    private static ItemInstance Copy(ItemInstance original, int count)
    {
        ItemInstance copy = original.Copy();
        copy.SetCount(count);
        copy.Tag.Remove(ItemInstance.TagEnch);
        return copy;
    }
}
