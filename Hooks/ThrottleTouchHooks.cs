using Arc;
using ArcCreate.Trains.Driving;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Hooks;

[Mixin(typeof(Inventory))]
public static class ThrottleTouchHooks
{
    [Inject("set_Selected", At.Head)]
    public static void ChooseThrottle(Inventory self, int value, ref CallbackInfo ci)
    {
        if (ThrottleInput.Selected is { } selected && selected(self.Player, value))
            ci.Cancel();
    }
}
