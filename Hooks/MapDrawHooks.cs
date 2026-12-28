using Arc;
using ArcCreate.Rendering.Trains;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Hooks;

[Mixin(typeof(MapInstance))]
public static class MapDrawHooks
{
    [Inject("Draw", At.Return)]
    public static void DrawStations(MapInstance __instance, Player player, ref CallbackInfo ci)
    {
        StationMarks.Draw(__instance);
    }
}
