using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ConsolesForever.Blocks;

namespace ArcCreate.Decoration.Metalwork;

internal static class CreateMetalwork
{
    private const float Hardness = 3.0f;
    private const float Resistance = 6.0f;

    internal static void RegisterIron()
    {
        AddIron("industrial_iron_block");
        AddIron("weathered_iron_block");
    }

    internal static ArcBlockSettings MakeSettings(MaterialColor color, SoundType sounds)
    {
        return ArcBlockSettings.Of(Material.Metal, color).Strength(Hardness, Resistance).Sounds(sounds)
            .BreakByTool(ArcToolTags.Pickaxes).BreakByHand(false);
    }

    private static void AddIron(string name)
    {
        BuildingBlocks.Add(name, new Block(Material.Metal),
            MakeSettings(MaterialColor.ColorGrey, SoundType.NetheriteBlock));
    }
}
