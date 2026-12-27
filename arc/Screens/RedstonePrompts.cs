using Arc.Api.Client.Hints;
using ArcCreate.Redstone.Links;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Screens;

internal static class RedstonePrompts
{
    private const string FrequencyPrompt = "tooltip.arccreate.set_frequency";
    private const string ModePrompt = "tooltip.arccreate.switch_mode";

    internal static void Register() => ButtonPromptCallback.Event.Register(ShowPrompt);

    private static void ShowPrompt(ButtonPrompts prompts)
    {
        if (prompts.GetTargetBlock() is { } state && state.GetBlock() is RedstoneLinkBlock)
            ShowLinkPrompt(prompts, state);
    }

    private static void ShowLinkPrompt(ButtonPrompts prompts, BlockState state)
    {
        Player player = prompts.GetPlayer();
        if (prompts.GetHeldItem().GetItem() is WrenchItem)
            return;
        if (player.IsSneaking())
        {
            if (prompts.GetHeldItem().IsEmpty())
                prompts.SetUse(ModePrompt);
            return;
        }

        HitResult hit = Minecraft.GetInstance().HitResult;
        BlockPos pos = hit.AsBlockPos;
        if (LinkSlots.FindHit(state, (float)(hit.Location.X - pos.X), (float)(hit.Location.Y - pos.Y),
                (float)(hit.Location.Z - pos.Z)) != null)
            prompts.SetUse(FrequencyPrompt);
    }
}
