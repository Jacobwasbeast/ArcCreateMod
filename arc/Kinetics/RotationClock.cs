using ConsolesForever.Core;

namespace ArcCreate.Kinetics;

internal static class RotationClock
{
    internal const float FullTurn = 360.0f;

    private const double DegreesPerTick = 0.3;
    private const float ToothOffset = 22.5f;

    private static long s_ticks;

    internal static void Tick() => s_ticks++;

    internal static double GetTime(float partialTicks) => s_ticks + (double)partialTicks;

    internal static float GetTurned(float speed, float partialTicks)
    {
        return (float)(GetTime(partialTicks) * speed * DegreesPerTick % FullTurn);
    }

    internal static float GetOffset(DirectionAxis axis, BlockPos pos)
    {
        return (AxisMath.AcrossSum(axis, pos) & 1) == 0 ? ToothOffset : 0.0f;
    }
}
