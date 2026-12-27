using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;
using ConsolesForever.Items;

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
        _transforms = ModelTransforms.Read(context, _models[0]);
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
}
