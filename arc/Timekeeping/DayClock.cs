using ConsolesForever.Levels;

namespace ArcCreate.Timekeeping;

internal static class DayClock
{
    internal const int HoursPerDay = 24;
    internal const int HoursPerTurn = 12;
    internal const int MinutesPerHour = 60;
    private const int DayLength = 24000;
    private const int HourLength = 1000;
    private const int DayStart = 6;
    private const int LostPace = 24;

    internal static (int Hours, int Minutes) Read(Level level)
    {
        int pace = level.Dimension.IsNaturalDimension() ? 1 : LostPace;
        int time = (int)(level.GetDayTime() * pace % DayLength);
        return ((time / HourLength + DayStart) % HoursPerDay, time % HourLength * MinutesPerHour / HourLength);
    }
}
