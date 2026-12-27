using System.Collections.Generic;
using Arc.Api.Registries;
using Arc.Api.Util;
using ArcCreate.Processing;
using ArcCreate.Settings.Server;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Crafters;

internal static class CrafterRecipes
{
    private const int TableSize = 3;

    private static DataRegistry<MechanicalRecipe> s_registry;

    internal static void Register()
    {
        s_registry = DataRegistry<MechanicalRecipe>.CreateSynced(new Identifier(CreateMod.Id, "mechanical_crafting"),
            MechanicalRecipe.Read);
    }

    internal static ItemInstance Make(Level level, CrafterGrid grid)
    {
        var pattern = new CraftedPattern(grid);
        ItemInstance made = MakeOnTable(level, pattern);
        if (!made.IsEmpty())
            return made;
        foreach (KeyValuePair<Identifier, MechanicalRecipe> entry in s_registry.Entries)
            if (entry.Value.Matches(pattern))
                return entry.Value.Make();
        return ItemInstance.Empty;
    }

    private static ItemInstance MakeOnTable(Level level, CraftedPattern pattern)
    {
        if (!RecipeSettings.CraftsRegular.IsOn || pattern.Width > TableSize || pattern.Height > TableSize)
            return ItemInstance.Empty;
        var table = new CraftingContainer(null, TableSize, TableSize);
        for (int row = 0; row < pattern.Height; row++)
        for (int column = 0; column < pattern.Width; column++)
            if (!pattern.GetStack(column, row).IsEmpty())
                table.SetItem((uint)(column + row * TableSize), pattern.GetStack(column, row).Copy());
        foreach (Recipe recipe in Recipes.GetInstance().GetRecipes(RecipeCategory.Crafting))
            if (!CraftingConversion.IsManual(recipe) && recipe.Matches(table, level))
                return recipe.Assemble(table);
        return ItemInstance.Empty;
    }
}
