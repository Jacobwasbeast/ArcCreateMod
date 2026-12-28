using Arc.Api.Client.Hints;
using ArcCreate.Trains.Relocation;
using ConsolesForever.Client.Players;

namespace ArcCreate.Screens;

internal static class RelocationPrompts
{
    private const string MovePrompt = "tooltip.arccreate.relocate_here";
    private const string CancelPrompt = "tooltip.arccreate.relocate_cancel";

    internal static void Register() => ButtonPromptCallback.Event.Register(ShowPrompt);

    private static void ShowPrompt(ButtonPrompts prompts)
    {
        if (prompts.GetPlayer() is not LocalPlayer { UserIndex: >= 0 } player || !RelocationPick.Of(player).IsActive)
            return;
        if (player.IsSneaking())
            prompts.SetUse(CancelPrompt);
        else if (RelocationPick.Of(player).Spot is { IsFree: true })
            prompts.SetUse(MovePrompt);
        else
            prompts.ClearUse();
    }
}
