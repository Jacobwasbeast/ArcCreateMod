using ConsolesForever.Client;

namespace ArcCreate.Screens;

internal static class GameTicks
{
    internal static int Elapsed => Minecraft.GetInstance().Timer.ElapsedTicks;
    internal static float Partial => Minecraft.GetInstance().Timer.RenderPartialTicks;
}
