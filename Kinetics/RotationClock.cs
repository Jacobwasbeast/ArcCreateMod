using ConsolesForever.Core;

namespace ArcCreate.Kinetics;

internal static class RotationClock
{
    internal const float FullTurn = 360.0f;

    private const double DegreesPerTick = 0.3;
    private const float ToothOffset = 22.5f;

    internal static long Ticks { get; private set; }

    internal static void Tick() => Ticks++;

    internal static long Set(long ticks)
    {
        long before = Ticks;
        Ticks = ticks;
        return before;
    }

    internal static double GetTime(float partialTicks) => Ticks + (double)partialTicks;

    internal static float GetTurned(float speed, float partialTicks)
    {
        return (float)(GetTime(partialTicks) * speed * DegreesPerTick % FullTurn);
    }

    internal static float GetOffset(DirectionAxis axis, BlockPos pos)
    {
        return (AxisMath.AcrossSum(axis, pos) & 1) == 0 ? ToothOffset : 0.0f;
    }
}
