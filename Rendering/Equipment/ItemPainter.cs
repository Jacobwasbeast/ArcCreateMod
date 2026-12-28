using System;
using Arc.Api.Client.Models;
using Arc.Api.Util;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcCreate.Rendering.Equipment;

internal readonly struct ItemPainter
{
    private const float FullLight = 255.0f;
    private const float LeastSkyLight = 4.0f / 15.0f;
    private const int LightWidth = 65536;

    private readonly ItemRenderer _renderer;
    private readonly ItemInstance _stack;
    private readonly float _alpha;

    private ItemPainter(ItemRenderer renderer, ItemInstance stack, float alpha)
    {
        _renderer = renderer;
        _stack = stack;
        _alpha = alpha;
    }

    internal static ItemPainter Start(ItemRenderer renderer, ItemInstance stack, float alpha, ItemTransform transform,
        bool leftHand)
    {
        GlStateManager.PopMatrix();
        GlStateManager.PopMatrix();
        GlStateManager.PushMatrix();
        ItemTransforms.Apply(transform, leftHand);
        GlStateManager.PushMatrix();
        return new ItemPainter(renderer, stack, alpha);
    }

    internal void Draw(Identifier model)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(-0.5f, -0.5f, -0.5f);
        JavaModelTesselator.RenderItem(ModelLoadingRegistry.GetModel(model), _stack, _renderer.ItemColors, _alpha);
        GlStateManager.PopMatrix();
    }

    internal void DrawGlowing(Identifier model, LivingEntity holder, float light = 1.0f)
    {
        GlStateManager.MultiTexCoord2f(FullLight * light, FullLight * Math.Max(light, LeastSkyLight));
        Draw(model);
        if (holder == null)
            return;
        int own = holder.GetLightColor();
        GlStateManager.MultiTexCoord2f(own % LightWidth, own / LightWidth);
    }
}
