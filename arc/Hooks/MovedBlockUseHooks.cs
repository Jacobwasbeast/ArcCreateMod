using Arc;
using ArcCreate.Rendering.Contraptions;
using ConsolesForever.Client.Players;

namespace ArcCreate.Hooks;

[Mixin(typeof(LocalPlayerInteraction))]
public static class MovedBlockUseHooks
{
    private const int UseButton = 1;

    [Inject("Click", At.Head)]
    public static void UseMovedBlock(LocalPlayer localPlayer, int button, ref CallbackInfo ci, ref byte result)
    {
        if (button != UseButton || localPlayer.IsUsingItem() || localPlayer.HandsBusy || localPlayer.IsSleeping() ||
            !MovedBlockAim.Use(localPlayer))
            return;
        result = 0;
        ci.Cancel();
    }
}
