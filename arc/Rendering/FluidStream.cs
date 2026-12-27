using System;
using Arc.Api.Transfer;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering;

internal static class FluidStream
{
    private const float Ending = 5.0f;
    private const float Duration = 10.0f;
    private const float Thickness = 1.0f / 32.0f;
    private const float Middle = 0.5f;

    internal static float GetFlow(float ticks)
    {
        float progress = Math.Clamp(1.0f - (ticks - Ending) / Duration, 0.0f, 1.0f) * 2.0f - 1.0f;
        return 1.0f - progress * progress;
    }

    internal static void Draw(FluidVariant fluid, Level level, BlockPos pos, (float X, float Y, float Z) origin,
        float flow, float bottom, float top)
    {
        float radius = flow * Thickness;
        if (radius > 0.0f)
            FluidBox.Draw(fluid, level, pos, origin, (Middle - radius, bottom, Middle - radius),
                (Middle + radius, top, Middle + radius));
    }
}
