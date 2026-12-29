using Arc.Api.Client.Models;
using Arc.Api.Util;
using ArcCreate.Equipment.Goggles;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Items;

namespace ArcCreate.Rendering.Equipment;

internal static class GogglesRenderer
{
    private static readonly Identifier s_worn = new(CreateMod.Id, "block/goggles");

    internal static void Register() => ModelLoadingRegistry.Register(context => context.AddModel(s_worn));

    internal static bool DrawWorn(ItemRenderer renderer, ItemInstance stack, TransformType view, float alpha,
        bool leftHand)
    {
        if (view != TransformType.Head || stack.GetItem() != GogglesItem.Goggles)
            return false;
        JavaBakedModel worn = ModelLoadingRegistry.GetModel(s_worn);
        GlStateManager.PushMatrix();
        GlStateManager.EnableRescaleNormal();
        ItemTransforms.Apply(ItemTransforms.FromModel(worn, view), leftHand);
        GlStateManager.Translatef(-0.5f, -0.5f, -0.5f);
        JavaModelTesselator.RenderItem(worn, stack, renderer.ItemColors, alpha);
        GlStateManager.DisableRescaleNormal();
        GlStateManager.PopMatrix();
        return true;
    }
}
