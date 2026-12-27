using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ArcCreate.Inputs;
using ArcCreate.Redstone.Controllers;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcCreate.Rendering;

internal static class ControllerItemRenderer
{
    private const float RaisedTurn = -30.0f;
    private const float RaisedShift = 0.25f;

    private static readonly Identifier s_body = new(CreateMod.Id, ControllerPads.Body);
    private static readonly Identifier s_powered = new(CreateMod.Id, ControllerPads.PoweredBody);
    private static readonly Identifier s_button = new(CreateMod.Id, ControllerPads.Button);

    private static ItemTransforms s_transforms;

    internal static void Register()
    {
        ModelLoadingRegistry.Register(Load);
        BuiltinItemRendererRegistry.Register(CreateControllers.Controller, Render);
    }

    private static void Load(ModelLoadingContext context)
    {
        context.AddModel(s_body);
        context.AddModel(s_powered);
        context.AddModel(s_button);
        s_transforms = ModelTransforms.Read(context, s_body);
    }

    private static void Render(ItemRenderer renderer, ItemInstance stack, LivingEntity holder, TransformType view,
        float alpha, bool leftHand)
    {
        LocalPlayer player = holder as LocalPlayer ?? Minecraft.GetInstance().Player;
        ControllerSession session = player == null ? null : ControllerSession.Of(player);
        bool isFirstPerson = view is TransformType.FirstPersonLeftHand or TransformType.FirstPersonRightHand;
        bool isShown = session != null && (isFirstPerson || view == TransformType.GUI) &&
                       ReferenceEquals(stack, LinkedControllerItem.FindHeld(player));
        float partialTicks = Minecraft.GetInstance().Timer.RenderPartialTicks;
        GlStateManager.PopMatrix();
        GlStateManager.PopMatrix();
        GlStateManager.PushMatrix();
        ItemTransforms.Apply(s_transforms.GetTransform(view), leftHand);
        GlStateManager.PushMatrix();
        if (isShown && isFirstPerson)
            Raise(session.GetEquip(partialTicks), leftHand ? -1.0f : 1.0f);
        GlStateManager.Translatef(-0.5f, -0.5f, -0.5f);
        bool isPowered = isShown && session.Mode != ControllerMode.Idle && session.Lectern == null;
        Draw(renderer, stack, isPowered ? s_powered : s_body, alpha);
        for (int button = 0; isPowered && button < MoveButtons.Count; button++)
        {
            (float x, float z) = ControllerPads.GetPlace(button);
            GlStateManager.PushMatrix();
            GlStateManager.Translatef(x, -ControllerPads.Travel * session.GetDepression(button, partialTicks), z);
            Draw(renderer, stack, s_button, alpha);
            GlStateManager.PopMatrix();
        }
    }

    private static void Raise(float equip, float side)
    {
        GlStateManager.Translatef(0.0f, equip * RaisedShift, equip * RaisedShift * side);
        GlStateManager.Rotatef(equip * RaisedTurn * side, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(equip * RaisedTurn, 0.0f, 0.0f, 1.0f);
    }

    private static void Draw(ItemRenderer renderer, ItemInstance stack, Identifier model, float alpha)
    {
        JavaModelTesselator.RenderItem(ModelLoadingRegistry.GetModel(model), stack, renderer.ItemColors, alpha);
    }
}
