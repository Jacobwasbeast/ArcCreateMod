using System.Globalization;
using Arc.Api.Client.Models;
using Arc.Api.Util;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Packs;
using ConsolesForever.Util.Io;

namespace ArcCreate.Rendering;

internal static class ModelTransforms
{
    internal static ItemTransforms Read(ModelLoadingContext context, Identifier model)
    {
        JsonValue display = JavaData.JsonMember(context.LoadModel(model), "display");
        return new ItemTransforms(Read(display, "thirdperson_lefthand"), Read(display, "thirdperson_righthand"),
            Read(display, "firstperson_lefthand"), Read(display, "firstperson_righthand"), Read(display, "head"),
            Read(display, "gui"), Read(display, "ground"), Read(display, "fixed"));
    }

    private static ItemTransform Read(JsonValue display, string view)
    {
        JsonValue json = JavaData.JsonMember(display, view);
        if (json == null)
            return ItemTransform.NoTransform;
        (float X, float Y, float Z) rotation = ReadVector(json, "rotation", 0.0f);
        (float X, float Y, float Z) translation = ReadVector(json, "translation", 0.0f);
        (float X, float Y, float Z) scale = ReadVector(json, "scale", 1.0f);
        return ItemTransform.Deserialize(rotation.X, rotation.Y, rotation.Z, translation.X, translation.Y,
            translation.Z, scale.X, scale.Y, scale.Z);
    }

    private static (float X, float Y, float Z) ReadVector(JsonValue json, string name, float fallback)
    {
        JsonValue list = JavaData.JsonMember(json, name);
        return list == null
            ? (fallback, fallback, fallback)
            : (ReadNumber(list, 0), ReadNumber(list, 1), ReadNumber(list, 2));
    }

    private static float ReadNumber(JsonValue list, int index)
    {
        return float.Parse(list.Items[index].Text, CultureInfo.InvariantCulture);
    }
}
