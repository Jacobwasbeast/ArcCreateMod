using Arc.Api.Client.Models;
using Arc.Api.Util;
using ConsolesForever.Client.Models;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal static class GirderModels
{
    private const string Girder = "block/metal_girder/";
    private const string EncasedShaft = "block/metal_girder_encased_shaft/block";

    internal static void Load(ModelLoadingContext context)
    {
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
            context.AddModel(GetId(side));
        context.ModifyAfterBake((variant, atlas, model) =>
        {
            if (variant.Id.GetNamespace() != CreateMod.Id)
                return model;
            return variant.Id.GetPath() switch
            {
                Girder + "block_x" => new GirderModel(model, DirectionAxis.X),
                Girder + "block_z" => new GirderModel(model, DirectionAxis.Z),
                EncasedShaft => new GirderModel(model, null),
                _ => model
            };
        });
    }

    internal static JavaBakedModel GetBracket(Direction side) => ModelLoadingRegistry.GetModel(GetId(side));

    private static Identifier GetId(Direction side)
    {
        return new Identifier(CreateMod.Id, Girder + "bracket_" + side.Name);
    }
}
