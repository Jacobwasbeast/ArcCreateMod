using System;
using System.Globalization;
using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ArcCreate.Equipment.Blueprints;
using ConsolesForever.Blocks;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Players;
using ConsolesForever.Items;

namespace ArcCreate.Rendering.Equipment;

internal static class BlueprintReadout
{
    private const int Players = 4;
    private const int CrosshairRoom = 10;
    private const int Pitch = 21;
    private const int ArrowRoom = 30;
    private const int ArrowInset = 5;
    private const int ArrowDrop = 4;
    private const int ItemInset = 3;
    private const int CountRight = 20;
    private const int CountTop = 12;
    private const int Rise = 30;
    private const int TicksPerExample = 10;
    private const uint Gold = 0xFFFFAA00;
    private const uint White = 0xFFFFFFFF;

    private static readonly GuiRegion s_arrow = new(24, 51, 20, 12);
    private static readonly GuiRegion s_plain = new(0, 68, 22, 22);
    private static readonly GuiRegion s_held = new(0, 46, 22, 22);
    private static readonly GuiRegion s_craftable = new(27, 67, 24, 24);
    private static readonly ItemInstance s_barrier = new(Blocks.Barrier);
    private static readonly BlueprintPreview[] s_previews = { new(), new(), new(), new() };

    internal static void Register()
    {
        HudLayerRegistry.AttachAfter(VanillaHudLayers.Hotbar, new Identifier(CreateMod.Id, "blueprint"), Draw);
    }

    private static void Draw(HudDrawContext context, float tickDelta)
    {
        LocalPlayer player = Minecraft.GetInstance().LocalPlayers[context.PlayerId];
        if (player == null || player.IsSpectator() || context.PlayerId >= Players ||
            PlayerAims.Find(context.PlayerId) is not { Entity: BlueprintEntity blueprint } hit)
            return;
        BlueprintSection section = blueprint.GetSection(blueprint.FindSection(hit.Location));
        if (!section.HasIngredients)
            return;
        BlueprintPreview preview = s_previews[context.PlayerId];
        preview.Update(player, section);
        Draw(context, preview, player.TickCount / TicksPerExample);
    }

    private static void Draw(HudDrawContext context, BlueprintPreview preview, int step)
    {
        int width = Pitch * (preview.Held.Count + preview.Missing.Count + 1) + ArrowRoom;
        int x = (context.ScaledWidth - width) / 2;
        int belowCrosshair = Math.Min(context.ScaledHeight / 2 + CrosshairRoom, context.StatusTop - Pitch);
        int y = Math.Max(context.StatusTop - Rise, belowCrosshair);
        foreach (ItemInstance stack in preview.Held)
        {
            DrawSlot(context, s_held, stack, x, y);
            DrawCount(context, stack.GetCount(), stack.GetCount() > 1, White, x, y);
            x += Pitch;
        }

        foreach (MissingIngredient missing in preview.Missing)
        {
            DrawSlot(context, s_plain, missing.GetExample(step), x, y);
            DrawCount(context, missing.Stack.GetCount(), true, Gold, x, y);
            x += Pitch;
        }

        GuiSheet.Widgets.Draw(context.GetPainter(), s_arrow, x + ArrowInset, y + ArrowDrop, 1.0f, context.Opacity);
        x += ArrowRoom;
        if (preview.IsCraftable)
            GuiSheet.Widgets.Draw(context.GetPainter(), s_craftable, x - 1, y - 1, 1.0f, context.Opacity);
        else
            GuiSheet.Widgets.Draw(context.GetPainter(), s_plain, x, y, 1.0f, context.Opacity);
        context.DrawItem(preview.Result.IsEmpty() ? s_barrier : preview.Result, x + ItemInset, y + ItemInset);
        DrawCount(context, preview.Result.GetCount(), preview.Result.GetCount() > 1, White, x, y);
    }

    private static void DrawSlot(HudDrawContext context, GuiRegion slot, ItemInstance stack, int x, int y)
    {
        GuiSheet.Widgets.Draw(context.GetPainter(), slot, x, y, 1.0f, context.Opacity);
        context.DrawItem(stack, x + ItemInset, y + ItemInset);
    }

    private static void DrawCount(HudDrawContext context, int count, bool isShown, uint colour, int x, int y)
    {
        if (!isShown)
            return;
        MenuPainter painter = context.GetPainter();
        string text = count.ToString(CultureInfo.InvariantCulture);
        painter.Text(text, x + CountRight - painter.Width(text), y + CountTop, colour, true);
    }
}
