using Arc;
using ArcCreate.Rendering.Equipment;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcCreate.Hooks;

[Mixin(typeof(ItemRenderer))]
public static class WornGogglesHooks
{
    [Inject(nameof(ItemRenderer.RenderStatic), At.Head)]
    public static void Draw(ItemRenderer self, ItemInstance item, LivingEntity entity, TransformType transformType,
        float alpha, bool leftHand, TextureAtlasSprite sprite, ref CallbackInfo ci)
    {
        if (GogglesRenderer.DrawWorn(self, item, transformType, alpha, leftHand))
            ci.Cancel();
    }
}
