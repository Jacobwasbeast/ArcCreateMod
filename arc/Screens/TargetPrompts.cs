using Arc.Api.Client.Hints;
using ArcCreate.Trains.Aiming;
using ArcCreate.Trains.Targets;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Client.Players;

namespace ArcCreate.Screens;

internal static class TargetPrompts
{
    private const string SelectPrompt = "tooltip.arccreate.select";
    private const string ClearPrompt = "tooltip.arccreate.clear_target";

    internal static void Register() => ButtonPromptCallback.Event.Register(ShowPrompt);

    private static void ShowPrompt(ButtonPrompts prompts)
    {
        if (prompts.GetPlayer() is not LocalPlayer { UserIndex: >= 0 } player ||
            prompts.GetHeldItem().GetItem() is not TargetItem)
            return;
        bool isTrack = TrackAim.Of(player).Curve != null ||
                       prompts.GetTargetBlock() is { } state && TrackBlock.Is(state);
        bool isPicked = TrackPick.Read(prompts.GetHeldItem()) != null;
        if (isPicked && player.IsSneaking())
            prompts.SetUse(ClearPrompt);
        else if (isTrack && TargetPreview.Of(player).Shown != null)
            prompts.SetUse(SelectPrompt);
        else if (isTrack || !isPicked)
            prompts.ClearUse();
    }
}
