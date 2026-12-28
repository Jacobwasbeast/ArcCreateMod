using Arc;
using ArcCreate.ChainConveyors;
using ConsolesForever.Client.Players;

namespace ArcCreate.Hooks;

[Mixin(typeof(LocalPlayerInteraction))]
public static class ChainClickHooks
{
    private const int UseButton = 1;

    [Inject("Click", At.Head)]
    public static void TakeBox(LocalPlayer localPlayer, int button, ref CallbackInfo ci, ref byte result)
    {
        if (button != UseButton || localPlayer.IsUsingItem() || localPlayer.HandsBusy || localPlayer.IsSleeping() ||
            localPlayer is not MultiplayerLocalPlayer { UserIndex: >= 0 } player ||
            !ChainHands.Of(player).TakeBox(player))
            return;
        result = 0;
        ci.Cancel();
    }
}
