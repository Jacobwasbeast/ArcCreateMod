using Arc;
using ArcCreate.Rendering;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcCreate.Hooks;

[Mixin(typeof(ItemEntityRenderer))]
public static class DroppedViewHooks
{
    [Redirect(nameof(ItemEntityRenderer.Render), "ItemTransforms::GetBlockTransforms")]
    public static ItemTransforms FindViews(ItemEntityRenderer self, Entity entity, double x, double y, double z,
        float yaw, float partialTick)
    {
        return ItemViews.Find(((ItemEntity)entity).GetItem());
    }

    [Redirect(nameof(ItemEntityRenderer.Render), "JavaBakedModel::RenderItem")]
    public static void Draw(JavaBakedModel model, ItemRenderer renderer, ItemInstance stack, LivingEntity holder,
        TransformType view, float alpha, bool leftHand)
    {
        ItemViews.DrawDropped(model, renderer, stack, holder, view, alpha, leftHand);
    }
}
