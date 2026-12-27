using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcCreate.Materials;

internal static class CreateMaterials
{
    private const int StoneLevel = 1;
    private const int IronLevel = 2;
    private const float CasingHardness = 1.5f;
    private const float OreStrength = 3.0f;
    private const float MetalHardness = 5.0f;
    private const float MetalResistance = 6.0f;
    private const int CopperVein = 18;
    private const int CopperVeins = 2;
    private const int CopperBottom = 40;
    private const int CopperTop = 85;
    private const int ZincVein = 14;
    private const int ZincVeins = 4;
    private const int ZincBottom = 15;
    private const int ZincTop = 70;

    internal static Block AndesiteCasing { get; private set; }
    internal static Block BrassCasing { get; private set; }

    internal static void Register()
    {
        CreateRegistry.AddItem("andesite_alloy", new Item());
        AndesiteCasing = AddCasing("andesite_casing");
        AddCasing("copper_casing");
        BrassCasing = AddCasing("brass_casing");
        OreGeneration.Add("copper_ore", AddOre("copper_ore", StoneLevel), CopperVein, CopperVeins, CopperBottom,
            CopperTop);
        OreGeneration.Add("zinc_ore", AddOre("zinc_ore", IronLevel), ZincVein, ZincVeins, ZincBottom, ZincTop);
        AddMetal("copper", StoneLevel);
        AddMetal("zinc", IronLevel);
        AddMetal("brass", IronLevel);
        CreateRegistry.AddItem("copper_sheet", new Item());
        CreateRegistry.AddItem("brass_sheet", new Item());
        CreateRegistry.AddItem("iron_sheet", new Item());
        CreateRegistry.AddItem("golden_sheet", new Item());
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
    }

    private static Block AddCasing(string name)
    {
        return AddCube(name, ArcBlockSettings.Of(Material.Wood).Strength(CasingHardness, MetalResistance)
            .Sounds(SoundType.Wood));
    }

    private static Block AddOre(string name, int level)
    {
        return AddCube(name, ArcBlockSettings.Of(Material.Stone).Strength(OreStrength)
            .BreakByTool(ArcToolTags.Pickaxes, level).BreakByHand(false));
    }

    private static void AddMetal(string name, int level)
    {
        CreateRegistry.AddItem(name + "_ingot", new Item());
        CreateRegistry.AddItem(name + "_nugget", new Item());
        AddCube(name + "_block", ArcBlockSettings.Of(Material.Metal).Strength(MetalHardness, MetalResistance)
            .Sounds(SoundType.Metal).BreakByTool(ArcToolTags.Pickaxes, level).BreakByHand(false));
    }

    private static Block AddCube(string name, ArcBlockSettings settings)
    {
        Block block = CreateRegistry.AddBlock(name, new Block(settings.GetMaterial()), settings);
        CreateRegistry.AddItem(name, new BlockItem(block));
        return block;
    }
}
