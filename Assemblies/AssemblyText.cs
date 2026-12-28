using ArcCreate.Processing;
using ConsolesForever.Util.Text;

namespace ArcCreate.Assemblies;

internal static class AssemblyText
{
    internal const string Prefix = "create.recipe.assembly.";
    private const string Place = "%1$s";
    private const string SecondPlace = "%2$s";

    internal static string Pressing(ProcessingRecipe recipe) => L10N.GetString(Prefix + "pressing");

    internal static string Cutting(ProcessingRecipe recipe) => L10N.GetString(Prefix + "cutting");

    internal static string Deploying(ProcessingRecipe recipe)
    {
        return Fill("deploying_item", recipe.Ingredients[1].Example.GetHoverName());
    }

    internal static string Filling(ProcessingRecipe recipe)
    {
        return Fill("spout_filling_fluid", recipe.Fluids[0].Name);
    }

    internal static string Fill(string key, string first, string second = "")
    {
        return L10N.GetString(Prefix + key).Replace(Place, first).Replace(SecondPlace, second);
    }
}
