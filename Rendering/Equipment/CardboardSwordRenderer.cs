using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ArcCreate.Equipment.Cardboard;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcCreate.Rendering.Equipment;

internal static class CardboardSwordRenderer
{
    private static readonly Identifier s_icon = new(CreateMod.Id, "item/cardboard_sword/icon");
    private static readonly Identifier s_held = new(CreateMod.Id, "item/cardboard_sword/item_in_hand");
    private static readonly Identifier s_flat = new("item/generated");

    private static ItemTransforms s_transforms;

    internal static void Register()
    {
        ModelLoadingRegistry.Register(context =>
        {
            context.AddModel(s_icon);
            context.AddModel(s_held);
            s_transforms = ModelTransforms.Read(context, s_flat);
        });
        BuiltinItemRendererRegistry.Register(CreateCardboardGear.Sword, Render);
    }

    private static void Render(ItemRenderer renderer, ItemInstance stack, LivingEntity holder, TransformType view,
        float alpha, bool leftHand)
    {
        ItemPainter.Start(renderer, stack, alpha, s_transforms.GetTransform(view), leftHand)
            .Draw(view == TransformType.GUI ? s_icon : s_held);
    }
}
