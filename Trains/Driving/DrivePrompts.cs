using System;
using Arc.Api.Client.Hints;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Util.Text;

namespace ArcCreate.Trains.Driving;

internal static class DrivePrompts
{
    internal const int ProgressBars = 30;
    internal const int BarStep = 2;
    internal const string StopKey = "tooltip.arccreate.train_stop";
    private const string WhistleKey = "tooltip.arccreate.train_whistle";
    private const string ApproachKey = "tooltip.arccreate.train_approach";
    private const string ArriveKey = "tooltip.arccreate.train_arrive";
    private const string ArrivedKey = "create.train.arrived_at";
    private const string DepartingKey = "create.train.departing_from";
    private const string AheadKey = "arccreate.train.station_ahead";

    internal static void Register() => ButtonPromptCallback.Event.Register(Show);

    internal static string Describe(DriveStatus status)
    {
        string key = status.Prompt switch
        {
            DrivePrompt.Arrived => ArrivedKey,
            DrivePrompt.Departing => DepartingKey,
            DrivePrompt.StationAhead => AheadKey,
            _ => null
        };
        return key == null
            ? string.Empty
            : L10N.GetString(key).Replace("%1$s", status.Station, StringComparison.Ordinal);
    }

    internal static int Measure(DriveStatus status)
    {
        return status.Prompt == DrivePrompt.Approaching
            ? ProgressBars * BarStep
            : Minecraft.GetInstance().Font.Width(Describe(status));
    }

    private static void Show(ButtonPrompts prompts)
    {
        if (prompts.GetPlayer() is not LocalPlayer { UserIndex: >= 0 } player ||
            DriveSession.Of(player) is not { IsDriving: true } session)
            return;
        if (session.HasWhistle)
            prompts.SetAttack(WhistleKey);
        else
            prompts.ClearAttack();
        prompts.ClearUse();
        Tooltips.OverwriteTooltip(player.UserIndex, ControllerActionId.Sneak, StopKey);
        if (session.Status.Prompt == DrivePrompt.StationAhead)
            Tooltips.OverwriteTooltip(player.UserIndex, ControllerActionId.Jump, ApproachKey);
        else if (session.Status.Prompt == DrivePrompt.Approaching)
            Tooltips.OverwriteTooltip(player.UserIndex, ControllerActionId.Jump, ArriveKey);
    }
}
