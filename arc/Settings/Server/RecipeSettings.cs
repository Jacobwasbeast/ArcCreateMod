namespace ArcCreate.Settings.Server;

internal static class RecipeSettings
{
    internal static ServerSwitch BrewsInMixer { get; } = new("recipes.allowBrewingInMixer", true);
    internal static ServerSwitch MixesShapeless { get; } = new("recipes.allowShapelessInMixer", true);
    internal static ServerSwitch PressesSquares { get; } = new("recipes.allowShapedSquareInPress", true);
    internal static ServerSwitch CraftsRegular { get; } = new("recipes.allowRegularCraftingInCrafter", true);
    internal static ServerSwitch CutsStone { get; } = new("recipes.allowStonecuttingOnSaw", true);
    internal static ServerNumber LightForRadiance { get; } =
        new("recipes.lightSourceCountForRefinedRadiance", 10, 1, 1024);
    internal static ServerSwitch MakesRadiance { get; } = new("recipes.enableRefinedRadianceRecipe", true);
    internal static ServerSwitch MakesShadowSteel { get; } = new("recipes.enableShadowSteelRecipe", true);

    internal static IServerSetting[] All { get; } =
    {
        BrewsInMixer, MixesShapeless, PressesSquares, CraftsRegular, CutsStone, LightForRadiance, MakesRadiance,
        MakesShadowSteel
    };
}
