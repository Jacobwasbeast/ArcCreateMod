using Arc.Api.Biomes;
using Arc.Api.Registries;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Levels.Generation.Features;

namespace ArcCreate.Materials;

internal static class OreGeneration
{
    internal static void Add(string name, Block ore, int size, int veins, int bottom, int top)
    {
        var id = new Identifier(CreateMod.Id, name);
        var feature = new OreFeature(ore.DefaultBlockState, size);
        Registry.Register(Registry.Features, id, feature);
        Registry.Register(BuiltinRegistries.ConfiguredFeature, id,
            ConfiguredFeature.Of(feature).Repeat(veins).RangeOf(bottom, top).SpreadHorizontally());
        BiomeModifications.AddFeature(BiomeSelectors.FoundInOverworld(), GenerationStep.Feature.UndergroundOres, id);
    }
}
