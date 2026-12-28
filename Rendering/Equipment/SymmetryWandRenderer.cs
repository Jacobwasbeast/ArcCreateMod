using System;
using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ArcCreate.Equipment.Symmetry;
using ArcCreate.Kinetics;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcCreate.Rendering.Equipment;

internal static class SymmetryWandRenderer
{
    private const float TicksPerSecond = 20.0f;
    private const float FloatHeight = 0.05f;
    private const float TurnsPerSecond = -10.0f;

    private static readonly Identifier s_body = new(CreateMod.Id, "item/wand_of_symmetry/item");
    private static readonly Identifier s_core = new(CreateMod.Id, "item/wand_of_symmetry/core");
    private static readonly Identifier s_coreGlow = new(CreateMod.Id, "item/wand_of_symmetry/core_glow");
    private static readonly Identifier s_bits = new(CreateMod.Id, "item/wand_of_symmetry/bits");

    private static ItemTransforms s_transforms;

    internal static void Register()
    {
        ModelLoadingRegistry.Register(context =>
        {
            context.AddModel(s_body);
            context.AddModel(s_core);
            context.AddModel(s_coreGlow);
            context.AddModel(s_bits);
            s_transforms = ModelTransforms.Read(context, s_body);
        });
        BuiltinItemRendererRegistry.Register(SymmetryWandItem.Wand, Render);
    }

    private static void Render(ItemRenderer renderer, ItemInstance stack, LivingEntity holder, TransformType view,
        float alpha, bool leftHand)
    {
        double time = RotationClock.GetTime(Minecraft.GetInstance().Timer.RenderPartialTicks) / TicksPerSecond;
        ItemPainter painter = ItemPainter.Start(renderer, stack, alpha, s_transforms.GetTransform(view), leftHand);
        painter.Draw(s_body);
        painter.DrawGlowing(s_core, holder);
        painter.DrawGlowing(s_coreGlow, holder);
        GlStateManager.Translatef(0.0f, (float)Math.Sin(time) * FloatHeight, 0.0f);
        GlStateManager.Rotatef((float)(time * TurnsPerSecond % RotationClock.FullTurn), 0.0f, 1.0f, 0.0f);
        painter.DrawGlowing(s_bits, holder);
    }
}
