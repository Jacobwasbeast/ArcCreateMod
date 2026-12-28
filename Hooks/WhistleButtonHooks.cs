using Arc;
using ArcCreate.Trains.Driving;
using ConsolesForever.Client.Players;

namespace ArcCreate.Hooks;

[Mixin(typeof(LocalPlayerInteraction))]
public static class WhistleButtonHooks
{
    private const int AttackButton = 0;

    [Inject("Click", At.Head)]
    public static void KeepClick(LocalPlayer localPlayer, int button, ref CallbackInfo ci, ref byte result)
    {
        if (!IsWhistle(localPlayer, button))
            return;
        result = 0;
        ci.Cancel();
    }

    [Inject("HandleMouseDown", At.Head)]
    public static void KeepHold(LocalPlayer localPlayer, int button, bool pressed, ref CallbackInfo ci)
    {
        if (pressed && IsWhistle(localPlayer, button))
            ci.Cancel();
    }

    private static bool IsWhistle(LocalPlayer player, int button)
    {
        return button == AttackButton && player.UserIndex >= 0 &&
               DriveSession.Of(player) is { IsDriving: true, HasWhistle: true };
    }
}
