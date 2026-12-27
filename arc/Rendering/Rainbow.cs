using ConsolesForever.Client.Renderer.State;

namespace ArcCreate.Rendering;

internal static class Rainbow
{
    internal const int White = 0xFFFFFF;
    private const int Steps = 256;
    private const int Parts = 6;
    private const int StepsPerTick = 100;
    private const float FullColor = 255.0f;

    internal static int GetColor(double ticks)
    {
        int step = (int)(ticks * StepsPerTick % (Steps * Parts));
        int rising = step % Steps;
        int falling = Steps - 1 - rising;
        return (step / Steps) switch
        {
            0 => Mix(Steps - 1, rising, 0),
            1 => Mix(falling, Steps - 1, 0),
            2 => Mix(0, Steps - 1, rising),
            3 => Mix(0, falling, Steps - 1),
            4 => Mix(rising, 0, Steps - 1),
            _ => Mix(Steps - 1, 0, falling)
        };
    }

    internal static void Apply(int color)
    {
        GlStateManager.Color4f((color >> 16 & 0xFF) / FullColor, (color >> 8 & 0xFF) / FullColor,
            (color & 0xFF) / FullColor, 1.0f);
    }

    private static int Mix(int red, int green, int blue) => red << 16 | green << 8 | blue;
}
