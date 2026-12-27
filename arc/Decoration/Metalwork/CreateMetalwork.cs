using System.Collections.Generic;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Materials;
using ConsolesForever.Blocks;

namespace ArcCreate.Decoration.Metalwork;

internal static class CreateMetalwork
{
    private const float Hardness = 3.0f;
    private const float Resistance = 6.0f;
    private const float LadderStrength = 0.4f;
    private const float BarsHardness = 5.0f;

    private static readonly (string Name, MaterialColor Color)[] s_metals =
    {
        ("andesite", MaterialColor.Stone), ("brass", MaterialColor.TerracottaYellow),
        ("copper", MaterialColor.ColorOrange)
    };

    internal static Dictionary<string, MetalScaffoldBlock> Scaffolds { get; } = new();
    internal static GirderBlock Girder { get; private set; }
    internal static GirderShaftBlock GirderShaft { get; private set; }

    internal static void RegisterGirderShaft()
    {
        GirderShaft = CreateRegistry.AddBlock("metal_girder_encased_shaft", new GirderShaftBlock(),
            MakeSettings(MaterialColor.ColorGrey, SoundType.NetheriteBlock).NonOpaque());
    }

    internal static void RegisterBrackets()
    {
        AddBracket("wooden_bracket", ArcBlockSettings.Of(Material.Decoration).Sounds(SoundType.Scaffolding)
            .BreakByTool(ArcToolTags.Axes).BreakByTool(ArcToolTags.Pickaxes));
        AddBracket("metal_bracket", ArcBlockSettings.Of(Material.Decoration).Sounds(SoundType.NetheriteBlock)
            .BreakByTool(ArcToolTags.Pickaxes));
    }

    internal static void RegisterFrames()
    {
        foreach ((string name, MaterialColor color) in s_metals)
            BuildingBlocks.Add(name + "_ladder", new MetalLadderBlock(),
                MakeLight(color).Strength(LadderStrength)).SetClimbable();
        foreach ((string name, MaterialColor color) in s_metals)
            BuildingBlocks.Add(name + "_bars", new MetalBarsBlock(),
                MakeSettings(color, CreateSoundTypes.Copper).Strength(BarsHardness, Resistance).NonOpaque());
        foreach ((string name, MaterialColor color) in s_metals)
            AddScaffold(name, color);
        Girder = BuildingBlocks.Add("metal_girder", new GirderBlock(),
            MakeSettings(MaterialColor.ColorGrey, SoundType.NetheriteBlock).NonOpaque());
    }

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

    private static ArcBlockSettings MakeLight(MaterialColor color)
    {
        return ArcBlockSettings.Of(Material.Decoration, color).Sounds(CreateSoundTypes.Copper)
            .BreakByTool(ArcToolTags.Pickaxes).NonOpaque();
    }

    private static void AddScaffold(string metal, MaterialColor color)
    {
        string name = metal + "_scaffolding";
        MetalScaffoldBlock scaffold = CreateRegistry.AddBlock(name, new MetalScaffoldBlock(), MakeLight(color));
        CreateRegistry.AddBuildingItem(name, new MetalScaffoldItem(scaffold));
        Scaffolds.Add(metal, scaffold);
    }

    private static void AddBracket(string name, ArcBlockSettings settings)
    {
        BracketBlock bracket = CreateRegistry.AddBlock(name, new BracketBlock(), settings.NonOpaque());
        CreateRegistry.AddItem(name, new BracketItem(bracket));
    }

    private static void AddIron(string name)
    {
        BuildingBlocks.Add(name, new Block(Material.Metal),
            MakeSettings(MaterialColor.ColorGrey, SoundType.NetheriteBlock));
    }
}
