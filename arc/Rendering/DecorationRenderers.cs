using Arc.Api.Client.Models;
using ArcCreate.Decoration.Palettes;
using ArcCreate.Materials;
using ArcCreate.Rendering.Connected;
using ConsolesForever.Blocks.Building;

namespace ArcCreate.Rendering;

internal static class DecorationRenderers
{
    internal static void Register()
    {
        ModelLoadingRegistry.Register(JoinedTextures.Load);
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
        JoinPalettes();
    }

    private static void JoinPalettes()
    {
        const string Folder = "palettes/stone_types/";
        foreach (PaletteStone stone in CreatePalettes.Stones)
        {
            var cap = new JoinedSheet(TileLayout.Full, Folder + "cap/" + stone.Name + "_cut_cap");
            var layers = new JoinedSheet(TileLayout.Layered, Folder + "layered/" + stone.Name + "_cut_layered");
            var pillar = new JoinedSheet(TileLayout.Rectangle, Folder + "pillar/" + stone.Name + "_cut_pillar");
            JoinedTextures.Register(new SheetJoining(layers, cap), stone.Layered);
            JoinedTextures.Register(new PillarJoining(pillar, cap), stone.Pillar);
        }
    }
}
