using System.Collections.Generic;
using Arc.Api.Client.Models;
using Arc.Api.Util;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcCreate.Rendering;

internal static class ItemViews
{
    private const float SlotScale = 0.88f;
    private const float DroppedScale = 4.0f;

    private static readonly Dictionary<Item, Identifier> s_models = new();
    private static Dictionary<Item, ItemTransforms> s_views = new();

    internal static void Register() => ModelLoadingRegistry.Register(Load);

    internal static void Add(Item item, Identifier model) => s_models.Add(item, model);

    internal static ItemTransforms Find(ItemInstance stack)
    {
        return s_views.TryGetValue(stack.GetItem(), out ItemTransforms views)
            ? views
            : ItemTransforms.GetBlockTransforms();
    }

    internal static void DrawDropped(JavaBakedModel model, ItemRenderer renderer, ItemInstance stack,
        LivingEntity holder, TransformType view, float alpha, bool leftHand)
    {
        if (!s_views.TryGetValue(stack.GetItem(), out ItemTransforms views))
        {
            model.RenderItem(renderer, stack, holder, view, alpha, leftHand);
            return;
        }

        GlStateManager.Translatef(0.5f, 0.5f, 0.5f);
        GlStateManager.Scalef(DroppedScale, DroppedScale, DroppedScale);
        GlStateManager.PushMatrix();
        ItemTransforms.Apply(views.GetTransform(view), leftHand);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(-0.5f, -0.5f, -0.5f);
        model.RenderItem(renderer, stack, holder, view, alpha, leftHand);
        GlStateManager.PopMatrix();
        GlStateManager.PopMatrix();
    }

    private static void Load(ModelLoadingContext context)
    {
        var reader = new ModelTransforms(context);
        var fitted = new Dictionary<ItemTransforms, ItemTransforms>();
        var views = new Dictionary<Item, ItemTransforms>();
        foreach (KeyValuePair<Item, Identifier> entry in s_models)
        {
            ItemTransforms read = reader.Read(entry.Value);
            if (!fitted.TryGetValue(read, out ItemTransforms fit))
            {
                fit = new ItemTransforms(read) { Gui = FitSlot(read.Gui) };
                fitted.Add(read, fit);
            }

            views.Add(entry.Key, fit);
        }

        s_views = views;
    }

    private static ItemTransform FitSlot(ItemTransform gui)
    {
        return new ItemTransform(gui.Rotation, Shrink(gui.Translation), Shrink(gui.Scale), false);
    }

    private static Vector3f Shrink(Vector3f size)
    {
        return new Vector3f(size.X * SlotScale, size.Y * SlotScale, size.Z * SlotScale);
    }
}
