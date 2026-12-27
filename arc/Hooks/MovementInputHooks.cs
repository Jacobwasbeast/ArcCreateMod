using Arc;
using ArcCreate.Redstone.Controllers;
using ArcCreate.Trains.Driving;
using ConsolesForever.Client.Input;
using ConsolesForever.Client.Players;

namespace ArcCreate.Hooks;

[Mixin(typeof(Input))]
public static class MovementInputHooks
{
    [Inject("Tick", At.Return)]
    public static void TakeOver(Input self, LocalPlayer player, ref CallbackInfo ci)
    {
        ControllerSession.Of(player).Tick(player, self);
        DriveSession.Of(player).Tick(player, self);
    }
}
