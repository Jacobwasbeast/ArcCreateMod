using Arc.Api.Client.Hints;
using ArcCreate.Equipment.Clipboards;
using ArcCreate.Equipment.Clipboards.Copying;
using ArcCreate.Settings;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Screens.Clipboards;

internal static class ClipboardPrompts
{
    private const string EntriesPrompt = "tooltip.arccreate.copy_entries";
    private const string CopyPrompt = "tooltip.arccreate.copy_settings";
    private const string PastePrompt = "tooltip.arccreate.paste_settings";

    internal static void Register()
    {
        ClipboardUse.IsAttackHeld = AttackHold.IsHeld;
        ButtonPromptCallback.Event.Register(ShowPrompt);
    }

    private static void ShowPrompt(ButtonPrompts prompts)
    {
        Player player = prompts.GetPlayer();
        if (player is not LocalPlayer || player.IsSneaking() || prompts.GetTargetBlock() == null ||
            prompts.GetHeldItem().GetItem() is not ClipboardItem || !SettingRights.MayChange(player))
            return;
        HitResult hit = Minecraft.GetInstance().HitResult;
        BlockEntity entity = player.Level.GetBlockEntity(hit.AsBlockPos);
        if (entity is ClipboardBlockEntity)
        {
            prompts.SetUse(EntriesPrompt);
            prompts.ClearAttack();
            return;
        }

        if (entity == null || !CopiedSettings.IsOn(entity, hit.Direction))
            return;
        prompts.SetUse(CopyPrompt);
        if (ClipboardContent.FindCopiedValues(prompts.GetHeldItem()) is not { } values)
            return;
        if (CopiedSettings.CanPaste(values, entity, hit.Direction))
            prompts.SetAttack(PastePrompt);
        else
            prompts.ClearAttack();
    }
}
