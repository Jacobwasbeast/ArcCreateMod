using System;
using Arc.Api.Client.Models;
using ConsolesForever.Client.Renderer.Textures;

namespace ArcCreate.Rendering;

internal static class TankModels
{
    private const string Regular = "block/fluid_tank/";
    private const string Creative = "block/creative_";

    internal static void Load(ModelLoadingContext context)
    {
        context.ModifyAfterBake((variant, atlas, model) =>
        {
            if (variant.Id.GetNamespace() != CreateMod.Id || model.Quads.Count == 0)
                return model;
            string path = variant.Id.GetPath();
            if (path.StartsWith(Regular, StringComparison.Ordinal))
                return new TankModel(model, Find(atlas, "fluid_tank", "fluid_tank_top", "fluid_tank_inner"));
            if (path.StartsWith(Creative, StringComparison.Ordinal) && HasTankName(path))
                return new TankModel(model, Find(atlas, "creative_fluid_tank", "creative_casing"));
            return model;
        });
    }

    private static bool HasTankName(string path)
    {
        string part = path.Substring(Creative.Length);
        return part.StartsWith("top", StringComparison.Ordinal) ||
               part.StartsWith("middle", StringComparison.Ordinal) ||
               part.StartsWith("bottom", StringComparison.Ordinal) ||
               part.StartsWith("single", StringComparison.Ordinal);
    }

    private static JoinedSprite[] Find(IIconRegister atlas, params string[] names)
    {
        return Array.ConvertAll(names, name => new JoinedSprite(atlas, name));
    }
}
