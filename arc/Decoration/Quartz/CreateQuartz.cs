using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Items;

namespace ArcCreate.Decoration.Quartz;

internal static class CreateQuartz
{
    private const float BlockStrength = 1.5f;
    private const float TileHardness = 3.0f;
    private const float TileResistance = 6.0f;

    internal static void RegisterLamp()
    {
        QuartzLampBlock lamp = CreateRegistry.AddBlock("rose_quartz_lamp", new QuartzLampBlock(),
            ArcBlockSettings.CopyOf(Blocks.RedstoneLamp).MaterialColor(MaterialColor.TerracottaPink)
                .BreakByTool(ArcToolTags.Pickaxes));
        CreateRegistry.AddItem("rose_quartz_lamp", new BlockItem(lamp));
    }

    internal static void RegisterBlocks()
    {
        BuildingBlocks.Add("rose_quartz_block", new QuartzPillarBlock(), MakeSettings(BlockStrength, BlockStrength));
        BuildingBlocks.Add("rose_quartz_tiles", new Block(Material.Stone), MakeSettings(TileHardness, TileResistance));
        BuildingBlocks.Add("small_rose_quartz_tiles", new Block(Material.Stone),
            MakeSettings(TileHardness, TileResistance));
    }

    private static ArcBlockSettings MakeSettings(float hardness, float resistance)
    {
        return ArcBlockSettings.Of(Material.Stone, MaterialColor.TerracottaPink).Strength(hardness, resistance)
            .Sounds(SoundType.Stone).BreakByTool(ArcToolTags.Pickaxes).BreakByHand(false);
    }
}
