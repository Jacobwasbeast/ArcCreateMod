using Arc;
using ArcCreate.Trains.Driving;
using ConsolesForever.Client.Players;
using ConsolesForever.Entities.Players;
using ConsolesForever.Platform;

namespace ArcCreate.Hooks;

[Mixin(typeof(Inventory))]
public static class ThrottleTouchHooks
{
    private const float Slots = 9.0f;

    [Inject("set_Selected", At.Head)]
    public static void ChooseThrottle(Inventory self, int value, ref CallbackInfo ci)
    {
        if (self.Player is not LocalPlayer { UserIndex: >= 0 } player ||
            DriveSession.Of(player) is not { IsDriving: true } session ||
            !C4JInput.Instance.UsesTouch(player.UserIndex))
            return;
        session.Choose((value + 1) / Slots);
        ci.Cancel();
    }
}
