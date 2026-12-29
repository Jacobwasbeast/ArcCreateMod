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

    internal static void Register()
    {
        ModelLoadingRegistry.Register(context =>
        {
            context.AddModel(s_icon);
            context.AddModel(s_held);
        });
        BuiltinItemRendererRegistry.Register(CreateCardboardGear.Sword, Render);
    }

    private static void Render(ItemRenderer renderer, ItemInstance stack, LivingEntity holder, TransformType view,
        float alpha, bool leftHand)
    {
        ItemPainter.Start(renderer, stack, alpha).Draw(view == TransformType.GUI ? s_icon : s_held);
    }
}
