using Arc.Api.Client.Models;
using Arc.Api.Util;
using ArcCreate.Decoration.Cloths;
using ConsolesForever.Blocks;
using ConsolesForever.Client.Models;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal static class TableClothModels
{
    private const string Folder = "block/table_cloth/";

    internal static void Load(ModelLoadingContext context)
    {
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
            context.AddModel(GetCorner(side));
        context.ModifyAfterBake((variant, atlas, model) => IsCloth(variant.Id) ? new TableClothModel(model) : model);
    }

    internal static JavaBakedModel GetCornerModel(Direction side) => ModelLoadingRegistry.GetModel(GetCorner(side));

    private static bool IsCloth(Identifier id)
    {
        return id.GetNamespace() == CreateMod.Id && CreateCloths.TableCloths.Exists(cloth =>
            id.GetPath() == "block/" + Block.BlockRegistry.GetKey(cloth).Path);
    }

    private static Identifier GetCorner(Direction side)
    {
        Direction first = side.Axis == DirectionAxis.Z ? side : side.GetClockWise();
        Direction second = side.Axis == DirectionAxis.Z ? side.GetClockWise() : side;
        return new Identifier(CreateMod.Id, Folder + first.Name + "_" + second.Name);
    }
}
