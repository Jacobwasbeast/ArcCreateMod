using Arc;
using ArcCreate.Equipment.Cardboard;
using ArcCreate.Rendering.Equipment;
using ConsolesForever.Client.Renderer.Entities.Players;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Hooks;

[Mixin(typeof(PlayerRenderer))]
public static class DisguiseRenderHooks
{
    [Inject("Render", At.Head)]
    public static void DrawBox(PlayerRenderer self, Entity entity, double x, double y, double z, float yaw,
        float partialTick, ref CallbackInfo ci)
    {
        if (!CardboardDisguise.IsHiding(entity))
            return;
        HidingBoxes.Draw(self, (Player)entity, x, y, z, partialTick);
        ci.Cancel();
    }
}
