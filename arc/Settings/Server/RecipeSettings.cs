namespace ArcCreate.Settings.Server;

internal static class RecipeSettings
{
    internal static ServerSwitch BrewsInMixer { get; } = new("recipes.allowBrewingInMixer", true);
    internal static ServerSwitch MixesShapeless { get; } = new("recipes.allowShapelessInMixer", true);
    internal static ServerSwitch PressesSquares { get; } = new("recipes.allowShapedSquareInPress", true);
    internal static ServerSwitch CraftsRegular { get; } = new("recipes.allowRegularCraftingInCrafter", true);
    internal static ServerSwitch CutsStone { get; } = new("recipes.allowStonecuttingOnSaw", true);

    internal static IServerSetting[] All { get; } =
    {
        BrewsInMixer, MixesShapeless, PressesSquares, CraftsRegular, CutsStone
    };
}
