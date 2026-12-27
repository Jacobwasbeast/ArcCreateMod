namespace ArcCreate.Processing;

public static class ProcessingRecipes
{
    public static RecipeBook Milling { get; private set; }
    public static RecipeBook Crushing { get; private set; }
    public static RecipeBook Pressing { get; private set; }
    public static RecipeBook Mixing { get; private set; }
    public static RecipeBook Compacting { get; private set; }
    public static RecipeBook Splashing { get; private set; }
    public static RecipeBook Haunting { get; private set; }
    public static RecipeBook ItemApplication { get; private set; }
    public static RecipeBook Filling { get; private set; }
    public static RecipeBook Emptying { get; private set; }
    public static RecipeBook Polishing { get; private set; }
    public static RecipeBook Cutting { get; private set; }
    public static RecipeBook Deploying { get; private set; }

    internal static void Register()
    {
        Milling = new RecipeBook("milling");
        Crushing = new RecipeBook("crushing");
        Pressing = new RecipeBook("pressing");
        Mixing = new RecipeBook("mixing", CraftingConversion.ToMixing);
        Compacting = new RecipeBook("compacting", CraftingConversion.ToCompacting);
        Splashing = new RecipeBook("splashing");
        Haunting = new RecipeBook("haunting");
        ItemApplication = new RecipeBook("item_application");
        Filling = new RecipeBook("filling");
        Emptying = new RecipeBook("emptying");
        Polishing = new RecipeBook("sandpaper_polishing");
        Cutting = new RecipeBook("cutting");
        Deploying = new RecipeBook("deploying");
    }
}
