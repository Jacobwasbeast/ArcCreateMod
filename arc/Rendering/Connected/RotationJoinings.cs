using ArcCreate.Materials;
using ArcCreate.Relays.Encased;
using ConsolesForever.Blocks;

namespace ArcCreate.Rendering.Connected;

internal static class RotationJoinings
{
    internal static void Register()
    {
        JoinEncased(CreateMaterials.AndesiteCasing, CasingSheets.Andesite, "andesite_encased_cogwheel_side");
        JoinEncased(CreateMaterials.BrassCasing, CasingSheets.Brass, "brass_encased_cogwheel_side");
    }

    private static void JoinEncased(Block casing, JoinedSheet sheet, string cogSide)
    {
        JoinedTextures.Register(
            new CasingJoining(sheet, (state, face) => face.Axis != CreateMod.Shaft.GetRotationAxis(state)),
            Encasings.Find(CreateMod.Shaft, casing));
        JoinedTextures.Register(new CogCasingJoining(sheet, cogSide), Encasings.Find(CreateMod.Cogwheel, casing));
        JoinedTextures.Register(new CogCasingJoining(sheet), Encasings.Find(CreateMod.LargeCogwheel, casing));
    }
}
