using Arc;
using ArcCreate.Rendering.Contraptions;
using ConsolesForever.Client.Renderer;

namespace ArcCreate.Hooks;

[Mixin(typeof(CameraSetup))]
public static class CameraDistanceHooks
{
    private static float s_usual;
    private static float s_usualBefore;

    [Inject("MoveCameraToPlayer", At.Head)]
    public static void PullBack(GameRenderer gameRenderer, float partialTick, ref CallbackInfo ci)
    {
        s_usual = gameRenderer.ThirdPersonDistance;
        s_usualBefore = gameRenderer.ThirdPersonDistanceO;
        float factor = RidingView.GetDistance(gameRenderer.Minecraft.Player, partialTick);
        gameRenderer.ThirdPersonDistance = s_usual * factor;
        gameRenderer.ThirdPersonDistanceO = s_usualBefore * factor;
    }

    [Inject("MoveCameraToPlayer", At.Return)]
    public static void Restore(GameRenderer gameRenderer, float partialTick, ref CallbackInfo ci)
    {
        gameRenderer.ThirdPersonDistance = s_usual;
        gameRenderer.ThirdPersonDistanceO = s_usualBefore;
    }
}
