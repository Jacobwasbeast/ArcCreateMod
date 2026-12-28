using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering;

internal static class BlockLight
{
    private const int LightWidth = 65536;

    internal static void Use(Level level, BlockPos pos, int glow = 0)
    {
        int light = level.GetLightColor(pos, glow, -1);
        GlStateManager.MultiTexCoord2f(light % LightWidth, light / LightWidth);
    }
}
