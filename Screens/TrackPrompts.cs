using Arc.Api.Client.Hints;
using Arc.Api.Event.Player;
using ArcCreate.Trains.Aiming;
using ArcCreate.Trains.Placement;
using ArcCreate.Trains.Tracks;
using ArcCreate.Wrenches;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;

namespace ArcCreate.Screens;

internal static class TrackPrompts
{
    private const string SelectPrompt = "tooltip.arccreate.select";
    private const string ConnectPrompt = "tooltip.arccreate.connect";
    private const string ClearPrompt = "tooltip.arccreate.clear_target";
    private const string WidestPrompt = "tooltip.arccreate.widest_turn";
    private const string TightPrompt = "tooltip.arccreate.tight_turn";
    private const string TakePrompt = "tooltip.arccreate.take_track";

    internal static void Register()
    {
        ButtonPromptCallback.Event.Register(ShowPrompt);
        AttackBlockCallback.Event.Register((player, level, hand, pos, side) =>
            player is LocalPlayer { UserIndex: >= 0 } local && TrackPreview.Of(local).IsTurning
                ? InteractionResult.Fail
                : InteractionResult.Pass);
    }

    private static void ShowPrompt(ButtonPrompts prompts)
    {
        if (prompts.GetPlayer() is not LocalPlayer { UserIndex: >= 0 } player)
            return;
        bool isSneaking = player.IsSneaking();
        if (prompts.GetHeldItem().GetItem() is TrackItem)
            ShowTrackPrompt(prompts, player, isSneaking);
        else if (prompts.GetHeldItem().GetItem() is WrenchItem && isSneaking && TrackAim.Of(player).Curve != null)
            prompts.SetUse(TakePrompt);
    }

    private static void ShowTrackPrompt(ButtonPrompts prompts, LocalPlayer player, bool isSneaking)
    {
        if (TrackStart.Exists(prompts.GetHeldItem()))
        {
            if (isSneaking)
                prompts.SetUse(ClearPrompt);
            else if (TrackPreview.Of(player).Plan is { IsValid: true })
                prompts.SetUse(ConnectPrompt);
            else
                prompts.ClearUse();
            if (TrackPreview.Of(player) is { IsTurning: true } preview)
                prompts.SetAttack(preview.IsWide ? TightPrompt : WidestPrompt);
        }
        else if (prompts.GetTargetBlock() is { } state && TrackBlock.Is(state))
        {
            prompts.SetUse(SelectPrompt);
        }
    }
}
