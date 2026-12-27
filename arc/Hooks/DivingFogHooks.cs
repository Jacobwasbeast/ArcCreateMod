using Arc;
using ArcCreate.Equipment.Diving;
using ConsolesForever.Blocks;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;

namespace ArcCreate.Hooks;

[Mixin(typeof(FogRenderer))]
public static class DivingFogHooks
{
    private const float WaterClarity = 6.25f;
    private const float LavaNear = -4.0f;
    private const float LavaFar = 20.0f;
    private const int LinearFog = 1;

    [ModifyArgument("SetupClearColor", "GlStateManager::FogEnd", 0)]
    public static float SeeThroughWater(float distance)
    {
        return Minecraft.GetInstance().GameRenderer.GetCamera() is LivingEntity wearer &&
               !DivingHelmetItem.FindWorn(wearer).IsEmpty()
            ? distance * WaterClarity
            : distance;
    }

    [Inject("SetupFog", At.Return)]
    public static void SeeThroughLava(GameRenderer gameRenderer, bool sky, float partialTick, ref CallbackInfo ci)
    {
        if (gameRenderer.GetCamera() is not LivingEntity wearer || wearer.HasEffect(MobEffects.Blindness) ||
            !DivingHelmetItem.FindWorn(wearer).GetItem().IsFireResistant || !IsInLava(gameRenderer, partialTick))
            return;
        GlStateManager.FogMode(LinearFog);
        GlStateManager.FogStart(LavaNear);
        GlStateManager.FogEnd(LavaFar);
    }

    private static bool IsInLava(GameRenderer renderer, float partialTick)
    {
        return Camera.GetBlockAt(renderer.Minecraft.Level, renderer.GetCamera(), partialTick).GetMaterial() ==
               Material.Lava;
    }
}
