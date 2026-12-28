using Arc.Api.Recipes;
using ConsolesForever.Items;
using ConsolesForever.Items.Materials;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;

namespace ArcCreate.Equipment.Toolboxes;

internal sealed class ToolboxDyeing : SpecialCraftingRecipe
{
    public override bool Matches(CraftingContainer grid, Level level) => !Assemble(grid).IsEmpty();

    public override ItemInstance Assemble(CraftingContainer grid)
    {
        ItemInstance toolbox = null;
        DyeColor color = null;
        for (uint slot = 0; slot < grid.GetContainerSize(); slot++)
        {
            ItemInstance item = grid.GetItem(slot);
            if (item.IsEmpty())
                continue;
            if (toolbox == null && item.GetItem() is ToolboxItem)
                toolbox = item;
            else if (color == null && DyeItem.GetColor(item.GetItem()) is { } dye)
                color = dye;
            else
                return ItemInstance.Empty;
        }

        if (toolbox == null || color == null)
            return ItemInstance.Empty;
        var dyed = new ItemInstance(CreateToolboxes.Find(color));
        if (toolbox.Tag != null)
            dyed.SetTag((CompoundTag)toolbox.Tag.Copy());
        return dyed;
    }
}
