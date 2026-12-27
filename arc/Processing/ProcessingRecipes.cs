using ArcCreate.Assemblies;

namespace ArcCreate.Processing;

public static class ProcessingRecipes
{
    private static RecipeBook[] s_assembling;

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
        Pressing = new RecipeBook("pressing", describe: AssemblyText.Pressing);
        Mixing = new RecipeBook("mixing", CraftingConversion.ToMixing, addMore: PotionMixing.AddRecipes);
        Compacting = new RecipeBook("compacting", CraftingConversion.ToCompacting);
        Splashing = new RecipeBook("splashing");
        Haunting = new RecipeBook("haunting");
        ItemApplication = new RecipeBook("item_application");
        Filling = new RecipeBook("filling", describe: AssemblyText.Filling);
        Emptying = new RecipeBook("emptying");
        Polishing = new RecipeBook("sandpaper_polishing");
        Cutting = new RecipeBook("cutting", describe: AssemblyText.Cutting);
        Deploying = new RecipeBook("deploying", describe: AssemblyText.Deploying);
        AssemblyRecipes.Register();
        s_assembling = new[] { Pressing, Filling, Cutting, Deploying };
    }

    internal static RecipeBook FindAssembling(string name)
    {
        foreach (RecipeBook book in s_assembling)
            if (book.Name == name)
                return book;
        return null;
    }
}
