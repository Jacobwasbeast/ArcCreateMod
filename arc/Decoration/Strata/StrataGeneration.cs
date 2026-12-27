using Arc.Api.Biomes;
using Arc.Api.Registries;
using Arc.Api.Util;
using ArcCreate.Decoration.Palettes;
using ConsolesForever.Blocks;

namespace ArcCreate.Decoration.Strata;

internal static class StrataGeneration
{
    private const int OverworldRarity = 25;
    private const int OverworldTop = 70;
    private const int NetherRarity = 18;
    private const int NetherBottom = 40;
    private const int NetherTop = 90;

    internal static void Register()
    {
        BiomeModifications.AddFeature(BiomeSelectors.FoundInOverworld(), GenerationStep.Feature.UndergroundOres,
            Add("striated_ores_overworld", new StrataFeature(MakeOverworld(),
                new[] { Blocks.Stone, Blocks.Granite, Blocks.Diorite, Blocks.Andesite }), OverworldRarity, 0,
                OverworldTop));
        BiomeModifications.AddFeature(BiomeSelectors.FoundInTheNether(), GenerationStep.Feature.UndergroundOres,
            Add("striated_ores_nether", new StrataFeature(MakeNether(),
                new[] { Blocks.Netherrack, Blocks.Basalt, Blocks.Blackstone }), NetherRarity, NetherBottom,
                NetherTop));
    }

    private static Identifier Add(string name, StrataFeature feature, int rarity, int bottom, int top)
    {
        var id = new Identifier(CreateMod.Id, name);
        Registry.Register(Registry.Features, id, feature);
        Registry.Register(BuiltinRegistries.ConfiguredFeature, id,
            ConfiguredFeature.Of(feature).ApplyChance(rarity).RangeOf(bottom, top));
        return id;
    }

    private static StrataPattern[] MakeOverworld()
    {
        return new[]
        {
            new StrataPattern(new StrataLayer(2, 2, 5, CreatePalettes.Scoria),
                new StrataLayer(2, 2, 3, Blocks.Andesite), new StrataLayer(1, 2, 2, Blocks.Andesite),
                new StrataLayer(1, 1, 2, Blocks.Diorite)),
            new StrataPattern(new StrataLayer(2, 2, 5, CreatePalettes.Crimsite),
                new StrataLayer(1, 2, 3, Blocks.Andesite, Blocks.Stone), new StrataLayer(1, 2, 2, Blocks.Stone),
                new StrataLayer(1, 1, 2, CreatePalettes.Limestone)),
            new StrataPattern(new StrataLayer(2, 2, 5, CreatePalettes.Asurine),
                new StrataLayer(1, 2, 3, Blocks.Andesite, Blocks.Stone), new StrataLayer(1, 2, 2, Blocks.Stone),
                new StrataLayer(1, 1, 2, Blocks.Diorite)),
            new StrataPattern(new StrataLayer(4, 2, 5, CreatePalettes.Veridium),
                new StrataLayer(2, 2, 3, Blocks.Andesite), new StrataLayer(2, 2, 2, Blocks.Andesite),
                new StrataLayer(3, 1, 2, Blocks.Basalt)),
            new StrataPattern(new StrataLayer(1, 1, 1, Blocks.Stone), new StrataLayer(3, 1, 1, Blocks.Diorite),
                new StrataLayer(2, 2, 4, CreatePalettes.Limestone)),
            new StrataPattern(new StrataLayer(2, 2, 5, CreatePalettes.Ochrum),
                new StrataLayer(2, 2, 3, Blocks.Andesite, Blocks.Stone), new StrataLayer(2, 1, 2, Blocks.Granite))
        };
    }

    private static StrataPattern[] MakeNether()
    {
        return new[]
        {
            new StrataPattern(new StrataLayer(1, 1, 1), new StrataLayer(2, 2, 5, CreatePalettes.Scoria),
                new StrataLayer(1, 1, 2, Blocks.Blackstone), new StrataLayer(1, 2, 3, Blocks.Basalt)),
            new StrataPattern(new StrataLayer(4, 1, 1), new StrataLayer(8, 2, 5, CreatePalettes.Scorchia),
                new StrataLayer(4, 1, 3, Blocks.SoulSoil, Blocks.SoulSand), new StrataLayer(1, 1, 1, Blocks.MagmaBlock),
                new StrataLayer(4, 2, 3, Blocks.Basalt))
        };
    }
}
