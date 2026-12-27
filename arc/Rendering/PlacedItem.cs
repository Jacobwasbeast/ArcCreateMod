using System.Globalization;
using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Packs;
using ConsolesForever.Util.Io;

namespace ArcCreate.Rendering;

internal sealed class PlacedItem
{
    private readonly Identifier[] _models;
    private ItemTransforms _transforms;

    private PlacedItem(string[] models)
    {
        _models = new Identifier[models.Length];
        for (int i = 0; i < models.Length; i++)
            _models[i] = new Identifier(CreateMod.Id, models[i]);
    }

    internal static void Register(Item item, params string[] models)
    {
        var placed = new PlacedItem(models);
        ModelLoadingRegistry.Register(placed.Load);
        BuiltinItemRendererRegistry.Register(item, placed.Render);
    }

    private void Load(ModelLoadingContext context)
    {
        foreach (Identifier model in _models)
            context.AddModel(model);
        JsonValue display = JavaData.JsonMember(context.LoadModel(_models[0]), "display");
        _transforms = new ItemTransforms(Read(display, "thirdperson_lefthand"), Read(display, "thirdperson_righthand"),
            Read(display, "firstperson_lefthand"), Read(display, "firstperson_righthand"), Read(display, "head"),
            Read(display, "gui"), Read(display, "ground"), Read(display, "fixed"));
    }

    private void Render(ItemRenderer renderer, ItemInstance stack, LivingEntity holder, TransformType view, float alpha,
        bool leftHand)
    {
        GlStateManager.PopMatrix();
        GlStateManager.PopMatrix();
        GlStateManager.PushMatrix();
        ItemTransforms.Apply(_transforms.GetTransform(view), leftHand);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(-0.5f, -0.5f, -0.5f);
        foreach (Identifier model in _models)
            JavaModelTesselator.RenderItem(ModelLoadingRegistry.GetModel(model), stack, renderer.ItemColors, alpha);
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
