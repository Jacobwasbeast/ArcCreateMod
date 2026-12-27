namespace ArcCreate.Processing;

public static class ProcessingRecipes
{
    public static ItemRecipes Milling { get; private set; }
    public static ItemRecipes Pressing { get; private set; }

    internal static void Register()
    {
        Milling = new ItemRecipes("milling");
        Pressing = new ItemRecipes("pressing");
    }
}
