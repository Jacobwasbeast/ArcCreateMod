using ArcCreate.Contraptions.Chassis;
using ArcCreate.Decoration.Copper;
using ArcCreate.Decoration.Doors;
using ArcCreate.Decoration.Glass;
using ArcCreate.Decoration.Metalwork;
using ArcCreate.Decoration.Palettes;
using ArcCreate.Materials;
using ConsolesForever.Blocks.Building;

namespace ArcCreate.Rendering.Connected;

internal static class DecorationJoinings
{
    private const string Palettes = "palettes/";
    private const string Stones = Palettes + "stone_types/";

    internal static void Register()
    {
        JoinCasings();
        JoinMetalwork();
        JoinedTextures.Register(new ChassisJoining("linear_chassis_side"), CreateChassis.Linear);
        JoinedTextures.Register(new ChassisJoining("secondary_linear_chassis_side"), CreateChassis.SecondaryLinear);
        JoinRoof(CreateCopper.Shingles);
        JoinRoof(CreateCopper.Tiles);
        JoinGlass();
        foreach (PaletteStone stone in CreatePalettes.Stones)
            JoinStone(stone);
    }

    private static void JoinCasings()
    {
        JoinedTextures.Register(new CasingJoining(CasingSheets.Andesite), CreateMaterials.AndesiteCasing);
        JoinedTextures.Register(new CasingJoining(CasingSheets.Brass), CreateMaterials.BrassCasing);
        JoinedTextures.Register(new CasingJoining(CasingSheets.Copper), CreateMaterials.CopperCasing);
        JoinedTextures.Register(new CasingJoining(CasingSheets.Shadow), CreateMaterials.ShadowCasing);
        JoinedTextures.Register(new CasingJoining(CasingSheets.Radiant), CreateMaterials.RadiantCasing);
        JoinedTextures.Register(new SheetJoining(CasingSheets.RailwaySide, CasingSheets.Railway),
            CreateMaterials.RailwayCasing);
        JoinedTextures.Register(
            new CasingJoining(CasingSheets.Andesite,
                (state, face) => state.GetValue(RotatedPillarBlock.RotatedPillarBlockAxisProperty) == face.Axis),
            CreateMod.Gearbox);
    }

    private static void JoinMetalwork()
    {
        JoinedTextures.Register(new ScaffoldJoining("andesite", CasingSheets.Andesite),
            CreateMetalwork.Scaffolds["andesite"]);
        JoinedTextures.Register(new ScaffoldJoining("brass", CasingSheets.Brass), CreateMetalwork.Scaffolds["brass"]);
        JoinedTextures.Register(new ScaffoldJoining("copper", CasingSheets.Copper),
            CreateMetalwork.Scaffolds["copper"]);
        JoinedTextures.Register(new GirderPoleJoining(), CreateMetalwork.Girder);
    }

    private static void JoinRoof(CopperRoof roof)
    {
        for (int stage = 0; stage < CopperRoof.StageCount; stage++)
        {
            string prefix = "copper/" + CopperRoof.GetPrefix(stage);
            JoinedTextures.Register(new RoofJoining(prefix + "copper_roof_top", prefix + roof.Texture),
                roof.GetBlocks(stage));
        }
    }

    private static void JoinGlass()
    {
        const string Plain = Palettes + "framed_glass";
        var framed = new JoinedSheet(TileLayout.Full, Plain);
        var horizontal = new JoinedSheet(TileLayout.Layered, Plain, Palettes + "horizontal_framed_glass");
        var vertical = new JoinedSheet(TileLayout.Vertical, Plain, Palettes + "vertical_framed_glass");
        JoinedTextures.Register(new SheetJoining(framed), CreateGlass.Framed);
        JoinedTextures.Register(new SheetJoining(horizontal, framed), CreateGlass.HorizontalFramed);
        JoinedTextures.Register(new SheetJoining(vertical, null), CreateGlass.VerticalFramed);
        JoinedTextures.Register(new TrapdoorJoining(framed), CreateDoors.GlassTrapdoor);
        JoinedTextures.Register(new PaneJoining(framed), CreateGlass.FramedPane);
        JoinedTextures.Register(new PaneJoining(horizontal), CreateGlass.HorizontalFramedPane);
        JoinedTextures.Register(new PaneJoining(vertical), CreateGlass.VerticalFramedPane);
        foreach (WindowSet window in CreateGlass.Windows)
            JoinWindow(window, new JoinedSheet(TileLayout.Vertical, Palettes + window.Name));
        JoinWindow(CreateGlass.OrnateIron,
            new JoinedSheet(TileLayout.Vertical, Palettes + CreateGlass.OrnateIron.Name));
        JoinWindow(CreateGlass.IndustrialIron,
            new JoinedSheet(TileLayout.Rectangle, Palettes + CreateGlass.IndustrialIron.Name));
        string weathered = Palettes + CreateGlass.WeatheredIron.Name;
        JoinWindow(CreateGlass.WeatheredIron, new JoinedSheet(TileLayout.Rectangle, weathered, weathered + "_1"),
            new JoinedSheet(TileLayout.Rectangle, weathered, weathered + "_2"),
            new JoinedSheet(TileLayout.Rectangle, weathered, weathered + "_3"),
            new JoinedSheet(TileLayout.Rectangle, weathered, weathered + "_4"));
    }

    private static void JoinWindow(WindowSet window, params JoinedSheet[] looks)
    {
        JoinedTextures.Register(new SheetJoining(looks), window.Window);
        JoinedTextures.Register(new PaneJoining(looks), window.Pane);
    }

    private static void JoinStone(PaletteStone stone)
    {
        var cap = new JoinedSheet(TileLayout.Full, Stones + "cap/" + stone.Name + "_cut_cap");
        var layers = new JoinedSheet(TileLayout.Layered, Stones + "layered/" + stone.Name + "_cut_layered");
        var pillar = new JoinedSheet(TileLayout.Rectangle, Stones + "pillar/" + stone.Name + "_cut_pillar");
        JoinedTextures.Register(new SheetJoining(layers, cap), stone.Layered);
        JoinedTextures.Register(new PillarJoining(pillar, cap), stone.Pillar);
    }
}
