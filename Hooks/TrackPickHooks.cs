using Arc;
using ArcCreate.Decoration.Jutting;
using ArcCreate.Trains.Aiming;
using ConsolesForever.Client.Renderer;

namespace ArcCreate.Hooks;

[Mixin(typeof(EntityPicker))]
public static class TrackPickHooks
{
    [Inject("PickAlongView", At.Return)]
    public static void AimAtTracks(GameRenderer gameRenderer, float partialTick, ref CallbackInfo ci)
    {
        JuttingAim.Pick(gameRenderer.Minecraft, gameRenderer.GetCamera(), partialTick);
        TrackAim.Pick(gameRenderer.Minecraft, gameRenderer.GetCamera(), partialTick);
    }
}
