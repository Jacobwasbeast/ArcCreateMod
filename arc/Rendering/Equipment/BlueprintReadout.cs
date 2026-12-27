using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ArcCreate.Equipment.Blueprints;
using ArcCreate.Rendering.Hud;
using ConsolesForever.Blocks;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Items;

namespace ArcCreate.Rendering.Equipment;

internal static class BlueprintReadout
{
    private const int Players = 4;
    private const int ArrowRoom = 30;
    private const int ArrowInset = 5;
    private const int ArrowDrop = 4;
    private const int TicksPerExample = 10;

    private static readonly GuiRegion s_arrow = new(24, 51, 20, 12);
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
        int columns = preview.Held.Count + preview.Missing.Count + 1;
        var row = new IngredientRow(context, IngredientRow.Pitch * columns + ArrowRoom);
        foreach (ItemInstance stack in preview.Held)
            row.AddHeld(stack);
        foreach (MissingIngredient missing in preview.Missing)
            row.AddMissing(missing.GetExample(step), missing.Stack.GetCount());
        row.AddPicture(s_arrow, ArrowInset, ArrowDrop, ArrowRoom);
        row.AddResult(preview.Result.IsEmpty() ? s_barrier : preview.Result, preview.IsCraftable ? s_craftable : null);
    }
}
