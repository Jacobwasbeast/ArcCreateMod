using Arc;
using ArcCreate.Rendering;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcCreate.Hooks;

[Mixin(typeof(ItemRenderer))]
public static class ItemViewHooks
{
    [Redirect(nameof(ItemRenderer.RenderStatic), "ItemTransforms::GetBlockTransforms")]
    public static ItemTransforms FindViews(ItemRenderer self, ItemInstance item, LivingEntity entity,
        TransformType transformType, float alpha, bool leftHand, TextureAtlasSprite sprite)
    {
        return ItemViews.Find(item);
    }
}
