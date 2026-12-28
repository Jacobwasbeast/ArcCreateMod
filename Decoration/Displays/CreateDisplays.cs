using System;
using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Items;

namespace ArcCreate.Decoration.Displays;

internal static class CreateDisplays
{
    private const string TubeName = "nixie_tube";
    private const int TubeLight = 5;
    private const float Hardness = 3.0f;
    private const float Resistance = 6.0f;

    internal static NixieTubeBlock[] NixieTubes { get; } = new NixieTubeBlock[DyeColor.ByBlockData.Length];
    internal static BlockEntityType<NixieTubeBlockEntity> NixieTubeType { get; private set; }
    internal static BlockEntityType<PlacardBlockEntity> PlacardType { get; private set; }
    internal static BlockEntityType<DisplayBoardBlockEntity> DisplayBoardType { get; private set; }

    internal static void Register()
    {
        foreach (DyeColor color in DyeColor.ByBlockData)
        {
            string name = color == DyeColor.Orange ? TubeName : color.GetJavaName() + "_" + TubeName;
            NixieTubes[color.BlockData] = CreateRegistry.AddBlock(name, new NixieTubeBlock(color),
                MakeSettings(MaterialColor.GetDyeMaterial(color)).Luminance(TubeLight));
        }

        CreateRegistry.AddItem(TubeName, new BlockItem(NixieTubes[DyeColor.Orange.BlockData]));
        var placard = new PlacardBlock();
        CreateRegistry.AddBlock("placard", placard, MakeSettings(MaterialColor.TerracottaOrange));
        CreateRegistry.AddItem("placard", new BlockItem(placard));
        NixieTubeType = CreateRegistry.AddType(TubeName, () => new NixieTubeBlockEntity(),
            Array.ConvertAll(NixieTubes, tube => (Block)tube));
        PlacardType = CreateRegistry.AddType("placard", () => new PlacardBlockEntity(), placard);
        var board = new DisplayBoardBlock();
        CreateRegistry.AddBlock("display_board", board, MakeSettings(MaterialColor.GetDyeMaterial(DyeColor.Gray)));
        CreateRegistry.AddItem("display_board", new KineticItem(board));
        DisplayBoardType = CreateRegistry.AddType("flap_display", () => new DisplayBoardBlockEntity(), board);
    }

    private static ArcBlockSettings MakeSettings(MaterialColor color)
    {
        return ArcBlockSettings.Of(Material.Metal, color).Strength(Hardness, Resistance).Sounds(SoundType.Metal)
            .BreakByTool(ArcToolTags.Pickaxes).BreakByHand(false).NonOpaque();
    }
}
