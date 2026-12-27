using Arc.Api.Client.Models;
using Arc.Api.Util;
using ConsolesForever.Client.Models;

namespace ArcCreate.Rendering.Tracks;

internal static class TrackModels
{
    private const string Track = "block/track/";
    private const string Girder = "block/metal_girder/segment_";

    private static readonly Identifier s_tie = new(CreateMod.Id, Track + "tie");
    private static readonly Identifier s_left = new(CreateMod.Id, Track + "segment_left");
    private static readonly Identifier s_right = new(CreateMod.Id, Track + "segment_right");
    private static readonly Identifier s_beam = new(CreateMod.Id, Girder + "middle");
    private static readonly Identifier s_top = new(CreateMod.Id, Girder + "top");
    private static readonly Identifier s_bottom = new(CreateMod.Id, Girder + "bottom");

    internal static int Loads { get; private set; }
    internal static JavaBakedModel Tie => ModelLoadingRegistry.GetModel(s_tie);
    internal static JavaBakedModel Left => ModelLoadingRegistry.GetModel(s_left);
    internal static JavaBakedModel Right => ModelLoadingRegistry.GetModel(s_right);
    internal static JavaBakedModel Beam => ModelLoadingRegistry.GetModel(s_beam);
    internal static JavaBakedModel Top => ModelLoadingRegistry.GetModel(s_top);
    internal static JavaBakedModel Bottom => ModelLoadingRegistry.GetModel(s_bottom);

    internal static void Load(ModelLoadingContext context)
    {
        Loads++;
        foreach (Identifier model in new[] { s_tie, s_left, s_right, s_beam, s_top, s_bottom })
            context.AddModel(model);
        context.ModifyAfterBake((variant, atlas, model) =>
            variant.Id.GetNamespace() == CreateMod.Id && FindYaw(variant.Id.GetPath()) is { } yaw
                ? new TiltedTrackModel(model, yaw)
                : model);
    }

    private static double? FindYaw(string path)
    {
        return path switch
        {
            Track + "x_ortho" => 0.0,
            Track + "diag" => 45.0,
            Track + "z_ortho" => 90.0,
            Track + "diag_2" => 135.0,
            _ => null
        };
    }
}
