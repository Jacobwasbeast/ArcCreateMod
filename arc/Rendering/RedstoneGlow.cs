using ConsolesForever.Client.Renderer.State;

namespace ArcCreate.Rendering;

internal static class RedstoneGlow
{
    private const float FullColour = 255.0f;
    private const float DarkRed = 0x2C / FullColour;
    private const float DarkGreen = 0x03 / FullColour;
    private const float BrightRed = 0xCD / FullColour;

    internal static void Begin(float strength)
    {
        GlStateManager.Color4f(DarkRed + (BrightRed - DarkRed) * strength, DarkGreen * (1.0f - strength), 0.0f, 1.0f);
    }

    internal static void End() => GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
}
