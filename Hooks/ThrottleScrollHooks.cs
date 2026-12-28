using Arc;
using ArcCreate.Trains.Driving;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Hooks;

[Mixin(typeof(Inventory))]
public static class ThrottleScrollHooks
{
    [Inject("SwapPaint", At.Head)]
    public static void ChangeThrottle(Inventory self, int direction, ref CallbackInfo ci)
    {
        if (ThrottleInput.Scrolled is { } scrolled && scrolled(self.Player, direction))
            ci.Cancel();
    }
}
