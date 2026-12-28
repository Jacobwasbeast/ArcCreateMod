using Arc;
using ArcCreate.Trains.Aiming;
using ArcCreate.Trains.Relocation;
using ConsolesForever.Client.Players;

namespace ArcCreate.Hooks;

[Mixin(typeof(LocalPlayerInteraction))]
public static class CurveClickHooks
{
    private const int AttackButton = 0;
    private const int UseButton = 1;

    [Inject("Click", At.Head)]
    public static void ClickCurve(LocalPlayer localPlayer, int button, ref CallbackInfo ci, ref byte result)
    {
        if (localPlayer.IsUsingItem() || localPlayer.HandsBusy || localPlayer.IsSleeping() ||
            localPlayer is not MultiplayerLocalPlayer player || TrackAim.Of(player).Curve == null ||
            button == UseButton && (RelocationPick.Of(player).IsActive || !CurveBreaking.Use(player)))
            return;
        result = 0;
        ci.Cancel();
    }

    [Inject("HandleMouseDown", At.Head)]
    public static void HoldAttack(LocalPlayer localPlayer, int button, bool pressed, ref CallbackInfo ci)
    {
        if (button == AttackButton)
            CurveBreaking.Hold(localPlayer, pressed && !localPlayer.HandsBusy);
    }
}
