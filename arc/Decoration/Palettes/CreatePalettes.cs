using System.Collections.Generic;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ConsolesForever.Blocks;

namespace ArcCreate.Decoration.Palettes;

internal static class CreatePalettes
{
    private const float VanillaHardness = 1.5f;
    private const float SoftHardness = 1.25f;
    private const float Resistance = 6.0f;
    private const float LimestoneResistance = 0.8f;
    private const float OchrumResistance = 0.75f;

    internal static List<PaletteStone> Stones { get; } = new();
    internal static Block Asurine { get; private set; }
    internal static Block Crimsite { get; private set; }
    internal static Block Limestone { get; private set; }
    internal static Block Ochrum { get; private set; }
    internal static Block Scoria { get; private set; }
    internal static Block Scorchia { get; private set; }
    internal static Block Veridium { get; private set; }

    internal static void Register()
    {
        AddVariants("granite", Blocks.Granite);
        AddVariants("diorite", Blocks.Diorite);
        AddVariants("andesite", Blocks.Andesite);
        Asurine = AddStone("asurine", MaterialColor.ColorBlue, SoftHardness, Resistance);
        Crimsite = AddStone("crimsite", MaterialColor.ColorRed, SoftHardness, Resistance);
        Limestone = AddStone("limestone", MaterialColor.Sand, SoftHardness, LimestoneResistance);
        Ochrum = AddStone("ochrum", MaterialColor.TerracottaYellow, SoftHardness, OchrumResistance);
        Scoria = AddStone("scoria", MaterialColor.ColorBrown, VanillaHardness, Resistance);
        Scorchia = AddStone("scorchia", MaterialColor.TerracottaGrey, VanillaHardness, Resistance);
        Veridium = AddStone("veridium", MaterialColor.WarpedNylium, SoftHardness, Resistance);
    }

    private static void AddVariants(string name, Block stone)
    {
        Stones.Add(new PaletteStone(name, MakeSettings(stone.MaterialColor, VanillaHardness, Resistance)));
    }

    private static Block AddStone(string name, MaterialColor color, float hardness, float resistance)
    {
        ArcBlockSettings settings = MakeSettings(color, hardness, resistance);
        Block stone = BuildingBlocks.Add(name, new Block(Material.Stone), settings);
        Stones.Add(new PaletteStone(name, settings));
        return stone;
    }

    private static ArcBlockSettings MakeSettings(MaterialColor color, float hardness, float resistance)
    {
        return ArcBlockSettings.Of(Material.Stone, color).Strength(hardness, resistance)
            .Sounds(SoundType.Stone).BreakByTool(ArcToolTags.Pickaxes).BreakByHand(false);
    }
}
