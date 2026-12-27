using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Assemblies;
using ArcCreate.Decoration.Casings;
using ArcCreate.Materials.Legends;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcCreate.Materials;

internal static class CreateMaterials
{
    private const int StoneLevel = 1;
    private const int IronLevel = 2;
    private const float CasingHardness = 1.5f;
    private const int RadiantLight = 12;
    private const float OreStrength = 3.0f;
    private const float AndesiteHardness = 1.5f;
    private const int FullLight = 15;
    private const float MetalHardness = 5.0f;
    private const float MetalResistance = 6.0f;
    private const int CopperVein = 18;
    private const int CopperVeins = 2;
    private const int CopperBottom = 40;
    private const int CopperTop = 85;
    private const int ZincVein = 12;
    private const int ZincVeins = 8;
    private const int ZincBottom = -63;
    private const int ZincTop = 71;

    internal static Block AndesiteCasing { get; private set; }
    internal static Block BrassCasing { get; private set; }
    internal static Block CopperCasing { get; private set; }
    internal static Block RailwayCasing { get; private set; }
    internal static Block ShadowCasing { get; private set; }
    internal static Block RadiantCasing { get; private set; }
    internal static Item CopperIngot { get; private set; }
    internal static Item Cardboard { get; private set; }
    internal static Item ChromaticCompound { get; private set; }
    internal static Item ShadowSteel { get; private set; }
    internal static Item RefinedRadiance { get; private set; }

    internal static void Register()
    {
        CreateRegistry.AddItem("andesite_alloy", new Item());
        AndesiteCasing = AddCasing("andesite_casing", MaterialColor.Podzol, SoundType.Wood);
        CopperCasing = AddCasing("copper_casing", MaterialColor.TerracottaSilver, CreateSoundTypes.Copper);
        BrassCasing = AddCasing("brass_casing", MaterialColor.TerracottaBrown, SoundType.Wood);
        RailwayCasing = AddCasing("railway_casing", MaterialColor.TerracottaCyan, SoundType.NetheriteBlock);
        ShadowCasing = AddUnlistedCasing("shadow_steel_casing", MaterialColor.ColorBlack, 0);
        RadiantCasing = AddUnlistedCasing("refined_radiance_casing", MaterialColor.Snow, RadiantLight);
        Item rawZinc = CreateRegistry.AddItem("raw_zinc", new Item());
        OreGeneration.Add("copper_ore", AddOre("copper_ore", new Block(Material.Stone), StoneLevel), CopperVein,
            CopperVeins, CopperBottom, CopperTop);
        OreGeneration.Add("zinc_ore", AddOre("zinc_ore", new RawOreBlock(rawZinc), IronLevel), ZincVein, ZincVeins,
            ZincBottom, ZincTop);
        AddCube("raw_zinc_block", ArcBlockSettings.Of(Material.Stone).Strength(MetalHardness, MetalResistance)
            .BreakByTool(ArcToolTags.Pickaxes, IronLevel).BreakByHand(false));
        foreach (string metal in new[]
                 {
                     "iron", "gold", "copper", "zinc", "osmium", "platinum", "silver", "tin", "lead", "quicksilver",
                     "aluminum", "uranium", "nickel"
                 })
            CreateRegistry.AddItem("crushed_raw_" + metal, new Item());
        AddCube("andesite_alloy_block", ArcBlockSettings.Of(Material.Stone).Strength(AndesiteHardness, MetalResistance)
            .BreakByTool(ArcToolTags.Pickaxes).BreakByHand(false));
        CreateRegistry.AddItem("experience_nugget", new ExperienceNuggetItem());
        AddCube("experience_block", new ExperienceBlock(), ArcBlockSettings.Of(Material.Metal)
            .Strength(MetalHardness, MetalResistance).Sounds(SoundType.Glass).Luminance(FullLight)
            .BreakByTool(ArcToolTags.Pickaxes).BreakByHand(false));
        CopperIngot = AddMetal("copper", StoneLevel);
        AddMetal("zinc", IronLevel);
        AddMetal("brass", IronLevel);
        CreateRegistry.AddItem("copper_sheet", new Item());
        CreateRegistry.AddItem("brass_sheet", new Item());
        CreateRegistry.AddItem("iron_sheet", new Item());
        CreateRegistry.AddItem("golden_sheet", new Item());
        CreateRegistry.AddItem("powdered_obsidian", new Item());
        CreateRegistry.AddItem("sturdy_sheet", new Item());
        CreateRegistry.AddItem("pulp", new Item());
        Cardboard = CreateRegistry.AddItem("cardboard", new Item());
        CreateRegistry.AddItem("transmitter", new Item());
        CreateRegistry.AddItem("precision_mechanism", new Item());
        CreateRegistry.AddItem("incomplete_precision_mechanism", new UnfinishedItem());
        CreateRegistry.AddItem("unprocessed_obsidian_sheet", new UnfinishedItem());
        CreateRegistry.AddItem("incomplete_track", new UnfinishedItem());
        CreateRegistry.AddItem("brass_hand", new Item());
        CreateRegistry.AddItem("crafter_slot_cover", new Item());
        CreateRegistry.AddItem("wheat_flour", new Item());
        CreateRegistry.AddItem("dough", new Item());
        CreateRegistry.AddItem("cinder_flour", new Item());
        CreateRegistry.AddItem("blaze_cake_base", new Item());
        CreateRegistry.AddItem("blaze_cake", new Item());
        CreateRegistry.AddItem("whisk", new Item());
        CreateRegistry.AddItem("propeller", new Item());
        CreateRegistry.AddItem("rose_quartz", new Item());
        CreateRegistry.AddItem("polished_rose_quartz", new Item());
        CreateRegistry.AddItem("electron_tube", new Item());
        ChromaticCompound = CreateRegistry.AddUnlistedItem("chromatic_compound", new ChromaticCompoundItem());
        ShadowSteel = CreateRegistry.AddUnlistedItem("shadow_steel", new LegendItem(false));
        RefinedRadiance = CreateRegistry.AddUnlistedItem("refined_radiance", new LegendItem(true));
    }

    private static Block AddCasing(string name, MaterialColor color, SoundType sounds)
    {
        Block casing = MakeCasing(name, color, sounds, 0);
        CreateRegistry.AddItem(name, new BlockItem(casing));
        return casing;
    }

    private static Block AddUnlistedCasing(string name, MaterialColor color, int light)
    {
        Block casing = MakeCasing(name, color, SoundType.Wood, light);
        CreateRegistry.AddUnlistedItem(name, new BlockItem(casing));
        return casing;
    }

    private static Block MakeCasing(string name, MaterialColor color, SoundType sounds, int light)
    {
        return CreateRegistry.AddBlock(name, new CasingBlock(Material.Stone), ArcBlockSettings.Of(Material.Stone, color)
            .Strength(CasingHardness, MetalResistance).Sounds(sounds).Luminance(light)
            .BreakByTool(ArcToolTags.Axes).BreakByTool(ArcToolTags.Pickaxes).BreakByHand(false));
    }

    private static Block AddOre(string name, Block block, int level)
    {
        return AddCube(name, block, ArcBlockSettings.Of(Material.Stone).Strength(OreStrength)
            .BreakByTool(ArcToolTags.Pickaxes, level).BreakByHand(false));
    }

    private static Item AddMetal(string name, int level)
    {
        Item ingot = CreateRegistry.AddItem(name + "_ingot", new Item());
        CreateRegistry.AddItem(name + "_nugget", new Item());
        AddCube(name + "_block", ArcBlockSettings.Of(Material.Metal).Strength(MetalHardness, MetalResistance)
            .Sounds(SoundType.Metal).BreakByTool(ArcToolTags.Pickaxes, level).BreakByHand(false));
        return ingot;
    }

    private static Block AddCube(string name, ArcBlockSettings settings)
    {
        return AddCube(name, new Block(settings.GetMaterial()), settings);
    }

    private static Block AddCube(string name, Block block, ArcBlockSettings settings)
    {
        CreateRegistry.AddBlock(name, block, settings);
        CreateRegistry.AddItem(name, new BlockItem(block));
        return block;
    }
}
