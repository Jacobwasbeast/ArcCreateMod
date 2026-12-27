using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ArcCreate.Equipment.Grips;
using ArcCreate.Kinetics;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Util.Math;

namespace ArcCreate.Rendering.Equipment;

internal static class GripRenderer
{
    private const float RestingStretch = 0.25f * 0.25f * 0.25f;
    private const float FoldedAngle = 24.0f;
    private const float StretchedAngle = 156.0f;
    private const float HalfTurn = 180.0f;
    private const float Pixel = 1.0f / 16.0f;
    private const float HalfLink = 5.5f * Pixel;
    private const float Link = 11.0f * Pixel;
    private const float CogPace = -2.0f;

    private static readonly Identifier s_grip = Name("item/extendo_grip/item");
    private static readonly Identifier s_cog = Name("item/extendo_grip/cog");
    private static readonly Identifier s_thinShort = Name("item/extendo_grip/thin_short");
    private static readonly Identifier s_wideShort = Name("item/extendo_grip/wide_short");
    private static readonly Identifier s_thinLong = Name("item/extendo_grip/thin_long");
    private static readonly Identifier s_wideLong = Name("item/extendo_grip/wide_long");
    private static readonly Identifier s_punching = Name("block/deployer/hand_punching");
    private static readonly Identifier s_pointing = Name("block/deployer/hand_pointing");
    private static readonly Identifier s_holding = Name("block/deployer/hand_holding");

    private static ItemTransforms s_transforms;

    internal static void Register()
    {
        ModelLoadingRegistry.Register(Load);
        BuiltinItemRendererRegistry.Register(ExtendoGripItem.Grip, Render);
        ClientTickEvents.EndClientTick.Register(game => GripSwing.TickAll());
    }

    internal static void ApplyTransform(TransformType view, bool leftHand)
    {
        ItemTransforms.Apply(s_transforms.GetTransform(view), leftHand);
    }

    internal static bool HoldsSolidBlock(ItemInstance held)
    {
        return held.GetItem() is BlockItem && BeltItemPainter.IsSolid(held);
    }

    private static Identifier Name(string model) => new(CreateMod.Id, model);

    private static void Load(ModelLoadingContext context)
    {
        foreach (Identifier model in new[]
                 {
                     s_grip, s_cog, s_thinShort, s_wideShort, s_thinLong, s_wideLong, s_punching, s_pointing,
                     s_holding
                 })
            context.AddModel(model);
        s_transforms = ModelTransforms.Read(context, s_grip);
    }

    private static void Render(ItemRenderer renderer, ItemInstance stack, LivingEntity holder, TransformType view,
        float alpha, bool leftHand)
    {
        float partialTicks = Minecraft.GetInstance().Timer.RenderPartialTicks;
        float stretch = RestingStretch;
        float turn = (float)(RotationClock.GetTime(partialTicks) * CogPace % RotationClock.FullTurn);
        Identifier hand = s_pointing;
        if (view is TransformType.FirstPersonLeftHand or TransformType.FirstPersonRightHand &&
            holder is LocalPlayer player)
        {
            stretch = GripSwing.Of(player).Get(partialTicks);
            turn += RotationClock.FullTurn * stretch;
            hand = ExtendoGripItem.IsGrip(player.GetOffhandItem()) && HoldsSolidBlock(player.GetMainHandItem())
                ? s_holding
                : s_punching;
        }

        ItemPainter painter = ItemPainter.Start(renderer, stack, alpha, s_transforms.GetTransform(view), leftHand);
        painter.Draw(s_grip);
        DrawLinks(painter, stretch, hand);
        GlStateManager.Translatef(0.0f, Pixel, 0.0f);
        GlStateManager.Rotatef(turn, 0.0f, 0.0f, 1.0f);
        GlStateManager.Translatef(0.0f, -Pixel, 0.0f);
        painter.Draw(s_cog);
    }

    private static void DrawLinks(ItemPainter painter, float stretch, Identifier hand)
    {
        float extension = Mth.Lerp(FoldedAngle, StretchedAngle, stretch);
        float half = extension / 2.0f;
        float opposite = HalfTurn - extension;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(0.0f, Pixel, -7.0f * Pixel);
        GlStateManager.Scalef(1.0f, 1.0f, 1.0f + stretch);
        GlStateManager.PushMatrix();
        DrawLink(painter, -half, s_thinShort, 0.0f, HalfLink);
        DrawLink(painter, -opposite, s_wideLong, 0.0f, Link);
        DrawLink(painter, opposite, s_thinShort, 0.5f * Pixel, 0.0f);
        GlStateManager.PopMatrix();
        GlStateManager.PushMatrix();
        DrawLink(painter, half - HalfTurn, s_wideShort, 0.0f, HalfLink);
        DrawLink(painter, opposite, s_thinLong, 0.0f, Link);
        DrawLink(painter, -opposite, s_wideShort, 0.5f * Pixel, HalfLink + 0.5f * Pixel);
        GlStateManager.Rotatef(HalfTurn - half, 1.0f, 0.0f, 0.0f);
        GlStateManager.Rotatef(HalfTurn, 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(0.0f, 0.0f, -4.0f * Pixel);
        GlStateManager.Scalef(1.0f, 1.0f, 1.0f / (1.0f + stretch));
        painter.Draw(hand);
        GlStateManager.PopMatrix();
        GlStateManager.PopMatrix();
    }

    private static void DrawLink(ItemPainter painter, float degrees, Identifier model, float lift, float next)
    {
        GlStateManager.Rotatef(degrees, 1.0f, 0.0f, 0.0f);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(0.0f, 0.5f + lift, 0.5f);
        painter.Draw(model);
        GlStateManager.PopMatrix();
        GlStateManager.Translatef(0.0f, next, 0.0f);
    }
}
