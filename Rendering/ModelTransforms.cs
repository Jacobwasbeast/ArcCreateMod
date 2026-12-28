using System.Collections.Generic;
using System.Globalization;
using Arc.Api.Client.Models;
using Arc.Api.Util;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Packs;
using ConsolesForever.Util.Io;

namespace ArcCreate.Rendering;

internal sealed class ModelTransforms
{
    private static readonly ItemTransforms s_none = new();

    private readonly ModelLoadingContext _context;
    private readonly Dictionary<Identifier, ItemTransforms> _found = new();

    internal ModelTransforms(ModelLoadingContext context)
    {
        _context = context;
    }

    internal static ItemTransforms Read(ModelLoadingContext context, Identifier model)
    {
        return new ModelTransforms(context).Read(model);
    }

    internal ItemTransforms Read(Identifier model)
    {
        if (_found.TryGetValue(model, out ItemTransforms known))
            return known;
        ItemTransforms transforms = s_none;
        if (_context.LoadModel(model) is { } json)
        {
            string parent = JavaData.JsonString(json, "parent");
            if (parent.Length != 0)
                transforms = Read(new Identifier(parent));
            if (JavaData.JsonMember(json, "display") is { } display)
                transforms = Combine(display, transforms);
        }

        _found.Add(model, transforms);
        return transforms;
    }

    private static ItemTransforms Combine(JsonValue display, ItemTransforms parent)
    {
        ItemTransform thirdRight = Read(display, "thirdperson_righthand");
        ItemTransform firstRight = Read(display, "firstperson_righthand");
        return new ItemTransforms(
            Read(display, "thirdperson_lefthand") ?? thirdRight ?? parent.ThirdPersonLeftHand,
            thirdRight ?? parent.ThirdPersonRightHand,
            Read(display, "firstperson_lefthand") ?? firstRight ?? parent.FirstPersonLeftHand,
            firstRight ?? parent.FirstPersonRightHand,
            Read(display, "head") ?? parent.Head,
            Read(display, "gui") ?? parent.Gui,
            Read(display, "ground") ?? parent.Ground,
            Read(display, "fixed") ?? parent.Fixed);
    }

    private static ItemTransform Read(JsonValue display, string view)
    {
        JsonValue json = JavaData.JsonMember(display, view);
        if (json == null)
            return null;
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
