using Arc;
using ArcCreate.Trains.Driving;
using ConsolesForever.Client.Players;
using ConsolesForever.Entities.Players;
using ConsolesForever.Platform;

namespace ArcCreate.Hooks;

[Mixin(typeof(Inventory))]
public static class ThrottleScrollHooks
{
    [Inject("SwapPaint", At.Head)]
    public static void ChangeThrottle(Inventory self, int direction, ref CallbackInfo ci)
    {
        if (self.Player is not LocalPlayer { UserIndex: >= 0 } player || DriveSession.Of(player) is not
                { IsDriving: true } session)
            return;
        bool isLeftUp = C4JInput.Instance.UsesKeyboard(player.UserIndex);
        session.Scroll(direction > 0 == isLeftUp ? 1 : -1);
        ci.Cancel();
    }
}
